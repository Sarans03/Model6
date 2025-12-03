using PZ_3.Model;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PZ_3.Pages
{
    public partial class Client : Page
    {
        public Client()
        {
            InitializeComponent();
        }

        // Обновленный конструктор, который принимает всю необходимую информацию
        public Client(UserAcc user, string role, string fullName, string greeting)
        {
            InitializeComponent();

            // Отображаем приветствие и полное имя пользователя
            if (!string.IsNullOrEmpty(fullName))
            {
                DisplayUserInfo(fullName, greeting);
            }

            // Если пользователь - сотрудник, проверяем рабочее время
            if (role == "Сотрудник")
            {
                CheckWorkTimeAccess();
            }
        }

        // Метод для отображения информации о пользователе
        private void DisplayUserInfo(string fullName, string greeting)
        {
            try
            {
                // Создаем TextBlock для отображения приветствия
                TextBlock greetingTextBlock = new TextBlock
                {
                    Text = $"{greeting}, {fullName}!",
                    FontSize = 20,
                    FontWeight = FontWeights.Bold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 20, 0, 0),
                    TextWrapping = TextWrapping.Wrap,
                    TextAlignment = TextAlignment.Center,
                    Foreground = Brushes.Black
                };

                // Добавляем TextBlock в Grid
                if (this.Content is Grid mainGrid)
                {
                    mainGrid.Children.Add(greetingTextBlock);
                }
                else
                {
                    // Если Content не Grid, создаем новый Grid
                    Grid newGrid = new Grid();
                    newGrid.Children.Add(greetingTextBlock);
                    this.Content = newGrid;
                }
            }
            catch (Exception ex)
            {
                // Логируем ошибку, но не прерываем работу приложения
                MessageBox.Show($"Ошибка при отображении приветствия: {ex.Message}");
            }
        }

        // Метод для проверки доступа сотрудника в рабочее время
        private void CheckWorkTimeAccess()
        {
            DateTime now = DateTime.Now;
            TimeSpan currentTime = now.TimeOfDay;
            TimeSpan startTime = new TimeSpan(10, 0, 0); // 10:00
            TimeSpan endTime = new TimeSpan(19, 0, 0);   // 19:00

            if (currentTime < startTime || currentTime > endTime)
            {
                // Если вне рабочего времени, блокируем доступ
                MessageBox.Show(
                    $"Доступ для сотрудников разрешен только с 10:00 до 19:00.\nТекущее время: {now:HH:mm}",
                    "Доступ ограничен",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                // Возвращаемся на страницу авторизации
                if (NavigationService != null)
                {
                    NavigationService.GoBack();
                }
            }
        }
    }
}