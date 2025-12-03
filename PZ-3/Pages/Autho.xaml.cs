using PZ_3.Pages;
using PZ_3.Services;
using PZ_3.Model;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.Windows.Threading;

namespace PZ_3.Pages
{
    public partial class Autho : Page
    {
        private int click = 0;
        private int failedAttempts = 0;

        // Таймер для блокировки интерфейса
        private DispatcherTimer lockTimer = new DispatcherTimer();
        private int timeRemaining = 10; // 10 секунд блокировки

        public Autho()
        {
            InitializeComponent();

            // Настройка таймера
            lockTimer.Interval = TimeSpan.FromSeconds(1);
            lockTimer.Tick += LockTimer_Tick;

            // Изначально скрываем таймер блокировки (если элемент существует)
            if (FindName("tbLockTimer") != null)
            {
                ((TextBlock)FindName("tbLockTimer")).Visibility = Visibility.Hidden;
            }
        }

        private void btnEnterGuests_Click(object sender, RoutedEventArgs e)
        {
            // Если окно заблокировано, не позволяем входить как гость
            if (!btnEnter.IsEnabled)
                return;

            // Для гостя используем пустые значения для ФИО и приветствия
            string greeting = GetGreeting();
            NavigationService.Navigate(new Client(null, "Гость", "Гость", greeting));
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
            string role = GetUserRole(user);

            // Для сотрудников проверяем рабочее время
            if (role == "Сотрудник" && !IsWorkTime())
            {
                MessageBox.Show("Доступ для сотрудников разрешен только с 10:00 до 19:00.");
                return;
            }

            // Сбрасываем счетчик неудачных попыток при успешном входе
            failedAttempts = 0;

            // Получаем приветствие и полное имя
            string greeting = GetGreeting();
            string fullName = GetFullName(user);

            LoadPage(role, user, fullName, greeting);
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
            // По умолчанию считаем пользователя клиентом
            return "Клиент";
        }

        // Метод для определения времени суток (согласно требованиям задания)
        private string GetGreeting()
        {
            DateTime now = DateTime.Now;
            TimeSpan currentTime = now.TimeOfDay;

            // 10.00-12.00 – Утро
            if (currentTime >= new TimeSpan(10, 0, 0) && currentTime <= new TimeSpan(12, 0, 0))
                return "Доброе утро";

            // 12.01-17.00 – День
            else if (currentTime > new TimeSpan(12, 0, 0) && currentTime <= new TimeSpan(17, 0, 0))
                return "Добрый день";

            // 17.01 – 19.00 – Вечер
            else if (currentTime > new TimeSpan(17, 0, 0) && currentTime <= new TimeSpan(19, 0, 0))
                return "Добрый вечер";

            return "Здравствуйте";
        }

        private string GetFullName(UserAcc user)
        {
            if (user == null)
                return "Гость";

            try
            {
                // Проверяем, есть ли связанные клиенты
                if (user.Client != null && user.Client.Any())
                {
                    // Берем первого клиента из коллекции
                    var client = user.Client.First();

                    string surname = client.Surname ?? "";
                    string name = client.Name ?? "";
                    string patronymic = client.Patronymic ?? "";
                    return $"{surname} {name} {(string.IsNullOrEmpty(patronymic) ? "" : patronymic)}".Trim();
                }

                // Если нет данных о клиенте, используем имя пользователя
                return user.UserName;
            }
            catch
            {
                // Если возникла ошибка при получении полного имени
                return user.UserName ?? "Гость";
            }
        }

        // Метод для проверки рабочего времени для сотрудников (10:00-19:00)
        private bool IsWorkTime()
        {
            DateTime now = DateTime.Now;
            TimeSpan startTime = new TimeSpan(10, 0, 0); // 10:00
            TimeSpan endTime = new TimeSpan(19, 0, 0);   // 19:00
            TimeSpan currentTime = now.TimeOfDay;

            return currentTime >= startTime && currentTime <= endTime;
        }

        // Обновленный метод LoadPage с передачей дополнительной информации
        private void LoadPage(string role, UserAcc user, string fullName, string greeting)
        {
            click = 0;
            switch (role)
            {
                case "Клиент":
                    NavigationService.Navigate(new Client(user, role, fullName, greeting));
                    break;
                default:
                    // По умолчанию считаем пользователя клиентом
                    NavigationService.Navigate(new Client(user, "Клиент", fullName, greeting));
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

            // Отображаем таймер, если элемент существует
            var lockTimerElement = FindName("tbLockTimer") as TextBlock;
            if (lockTimerElement != null)
            {
                lockTimerElement.Visibility = Visibility.Visible;
                timeRemaining = 10;
                lockTimerElement.Text = $"Окно заблокировано. Осталось: {timeRemaining} сек.";

                // Запускаем таймер
                lockTimer.Start();
            }
            else
            {
                // Если элемента нет, показываем MessageBox
                MessageBox.Show("Система заблокирована на 10 секунд из-за множества неудачных попыток входа.");
                // Запускаем таймер в любом случае
                lockTimer.Start();
            }
        }

        private void UnlockUI()
        {
            // Разблокируем все элементы управления
            tbLogin.IsEnabled = true;
            pswPassword.IsEnabled = true;
            tbCaptcha.IsEnabled = true;
            btnEnter.IsEnabled = true;
            btnEnterGuests.IsEnabled = true;

            // Скрываем таймер, если элемент существует
            var lockTimerElement = FindName("tbLockTimer") as TextBlock;
            if (lockTimerElement != null)
                lockTimerElement.Visibility = Visibility.Hidden;

            // Сбрасываем счетчики
            failedAttempts = 0;
            click = 0;
        }

        private void LockTimer_Tick(object sender, EventArgs e)
        {
            timeRemaining--;

            // Обновляем текст таймера, если элемент существует
            var lockTimerElement = FindName("tbLockTimer") as TextBlock;
            if (lockTimerElement != null)
                lockTimerElement.Text = $"Окно заблокировано. Осталось: {timeRemaining} сек.";

            if (timeRemaining <= 0)
            {
                lockTimer.Stop();
                UnlockUI();
            }
        }
    }
}