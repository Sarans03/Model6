using PZ_3.Pages;
using PZ_3.Services;
using PZ_3.Model; // ← Ваше пространство имён
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace PZ_3.Pages
{
    public partial class Autho : Page
    {
        private int click = 0;

        public Autho()
        {
            InitializeComponent();
        }

        private void btnEnterGuests_Click(object sender, RoutedEventArgs e)
        {
            // Переход на страницу клиента без сохранения в истории (гость)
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
            pswPassword.Clear(); // ← Используем PasswordBox
            tbCaptcha.Clear();
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            click++;
            string login = tbLogin.Text.Trim();
            string password = pswPassword.Password.Trim(); // ← Для PasswordBox

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Логин и пароль не могут быть пустыми!");
                return;
            }

            using (var db = new AirlineEntities1()) // ← Ваш контекст
            {
                var user = db.UserAcc.FirstOrDefault(u => u.UserName == login);
                if (user == null)
                {
                    MessageBox.Show("Пользователь не найден!");
                    if (click == 1) GenerateCaptcha();
                    return;
                }

                // Хэшируем введённый пароль
                string hashedInput = PasswordHasher.HashPassword(password);

                if (click == 1)
                {
                    if (hashedInput == user.PasswordHash)
                    {
                        string role = GetUserRole(user);
                        LoadPage(role, user);
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль!");
                        GenerateCaptcha();
                    }
                }
                else // click >= 2
                {
                    if (hashedInput == user.PasswordHash && tbCaptcha.Text == tblCaptcha.Text)
                    {
                        string role = GetUserRole(user);
                        LoadPage(role, user);
                    }
                    else
                    {
                        MessageBox.Show("Неверные данные или капча!");
                        click = 0;
                        GenerateCaptcha();
                    }
                }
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
    }
}