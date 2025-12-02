using PZ_3.Pages;
using PZ_3.Services;
using PZ_3.Model;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.Windows.Threading; // Добавлено для работы с таймером

namespace PZ_3.Pages
{
    public partial class Autho : Page
    {
        private int click = 0;
        private int failedAttempts = 0; // Счетчик неудачных попыток

        // Таймер для блокировки интерфейса
        private DispatcherTimer lockTimer = new DispatcherTimer();
        private int timeRemaining = 10; // 10 секунд блокировки

        public Autho()
        {
            InitializeComponent();

            // Настройка таймера
            lockTimer.Interval = TimeSpan.FromSeconds(1);
            lockTimer.Tick += LockTimer_Tick;
        }

        private void btnEnterGuests_Click(object sender, RoutedEventArgs e)
        {
            // Если окно заблокировано, не позволяем входить как гость
            if (!btnEnter.IsEnabled)
                return;

            NavigationService.Navigate(new Client(null, null));
        }

        private void GenerateCaptcha()
        {
            // Показываем элементы капчи
            tblCaptcha.Visibility = Visibility.Visible;
            tbCaptcha.Visibility = Visibility.Visible;
            tbTimer.Visibility = Visibility.Visible;

            // Генерируем текст капчи
            string captchaText = CaptchaGenerator.GenerateCaptchaText(6);
            tblCaptcha.Text = captchaText;
            tblCaptcha.TextDecorations = TextDecorations.Strikethrough;

            // Очищаем поля
            pswPassword.Clear();
            tbCaptcha.Clear();
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            // Если окно заблокировано, не обрабатываем нажатие
            if (!btnEnter.IsEnabled)
                return;

            click++;
            failedAttempts++; // Увеличиваем счетчик неудачных попыток

            string login = tbLogin.Text.Trim();
            string password = pswPassword.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Логин и пароль не могут быть пустыми!");
                return;
            }

            using (var db = new AirlineEntities1())
            {
                var user = db.UserAcc.FirstOrDefault(u => u.UserName == login);
                if (user == null)
                {
                    HandleFailedLogin();
                    return;
                }

                // Хэшируем введённый пароль
                string hashedInput = PasswordHasher.HashPassword(password);

                if (click == 1)
                {
                    if (hashedInput == user.PasswordHash)
                    {
                        HandleSuccessfulLogin(user);
                    }
                    else
                    {
                        HandleFailedLogin();
                    }
                }
                else // click >= 2
                {
                    if (hashedInput == user.PasswordHash && tbCaptcha.Text == tblCaptcha.Text)
                    {
                        HandleSuccessfulLogin(user);
                    }
                    else
                    {
                        HandleFailedLogin();
                    }
                }
            }
        }

        private void HandleSuccessfulLogin(UserAcc user)
        {
            // Сбрасываем счетчик неудачных попыток при успешном входе
            failedAttempts = 0;
            string role = GetUserRole(user);
            LoadPage(role, user);
        }

        private void HandleFailedLogin()
        {
            if (click == 1)
            {
                MessageBox.Show("Неверный логин или пароль!");
                GenerateCaptcha();
            }
            else
            {
                MessageBox.Show("Неверные данные или капча!");
                click = 0;
                GenerateCaptcha();
            }

            // Проверяем, достигли ли мы 3 неудачных попыток
            if (failedAttempts >= 3)
            {
                LockUI();
            }
        }

        private string GetUserRole(UserAcc user)
        {
            if (user.Client != null) return "Клиент";
            if (user.Sotrudniki != null) return "Сотрудник";
            return "Неизвестная роль";
        }

        private void LoadPage(string role, UserAcc user)
        {
            click = 0;
            switch (role)
            {
                case "Клиент":
                    NavigationService.Navigate(new Client(user, role));
                    break;
                case "Сотрудник":
                    MessageBox.Show("Вход для сотрудников пока не реализован.");
                    break;
                default:
                    MessageBox.Show("Роль не поддерживается.");
                    break;
            }
        }

        // Методы для блокировки/разблокировки интерфейса
        private void LockUI()
        {
            // Блокируем все элементы управления
            tbLogin.IsEnabled = false;
            pswPassword.IsEnabled = false;
            tbCaptcha.IsEnabled = false;
            btnEnter.IsEnabled = false;
            btnEnterGuests.IsEnabled = false;

            // Отображаем таймер
            tbLockTimer.Visibility = Visibility.Visible;
            timeRemaining = 10;
            tbLockTimer.Text = $"Окно заблокировано. Осталось: {timeRemaining} сек.";

            // Запускаем таймер
            lockTimer.Start();
        }

        private void UnlockUI()
        {
            // Разблокируем все элементы управления
            tbLogin.IsEnabled = true;
            pswPassword.IsEnabled = true;
            tbCaptcha.IsEnabled = true;
            btnEnter.IsEnabled = true;
            btnEnterGuests.IsEnabled = true;

            // Скрываем таймер
            tbLockTimer.Visibility = Visibility.Hidden;

            // Сбрасываем счетчики
            failedAttempts = 0;
            click = 0;
        }

        private void LockTimer_Tick(object sender, EventArgs e)
        {
            timeRemaining--;
            tbLockTimer.Text = $"Окно заблокировано. Осталось: {timeRemaining} сек.";

            if (timeRemaining <= 0)
            {
                lockTimer.Stop();
                UnlockUI();
            }
        }
    }
}