using PZ_3.Model;
using System;
using System.Windows;
using System.Windows.Controls;

namespace PZ_3.Pages
{
    public partial class EmployeePage : Page
    {
        public EmployeePage()
        {
            InitializeComponent();
        }

        // Конструктор, принимающий данные пользователя
        public EmployeePage(UserAcc user, string role, string fullName, string greeting)
        {
            InitializeComponent();

            // Устанавливаем приветствие
            DisplayUserInfo(fullName, greeting);

            // Проверяем рабочее время
            CheckWorkTimeAccess();
        }

        // Метод для отображения информации о пользователе
        private void DisplayUserInfo(string fullName, string greeting)
        {
            // Создаем TextBlock для отображения приветствия
            TextBlock greetingTextBlock = new TextBlock
            {
                Text = $"{greeting}, {fullName}!",
                FontSize = 20,
                FontWeight = System.Windows.FontWeights.Bold,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                Margin = new System.Windows.Thickness(0, 20, 0, 0),
                TextWrapping = System.Windows.TextWrapping.Wrap,
                TextAlignment = System.Windows.TextAlignment.Center
            };

            // Добавляем TextBlock в Grid
            if (this.Content is Grid mainGrid)
            {
                mainGrid.Children.Add(greetingTextBlock);
            }
            else
            {
                Grid newGrid = new Grid();
                newGrid.Children.Add(greetingTextBlock);
                this.Content = newGrid;
            }
        }

        // Метод для проверки доступа в рабочее время
        private void CheckWorkTimeAccess()
        {
            DateTime now = DateTime.Now;
            TimeSpan currentTime = now.TimeOfDay;
            TimeSpan startTime = new TimeSpan(10, 0, 0);
            TimeSpan endTime = new TimeSpan(19, 0, 0);

            if (currentTime < startTime || currentTime > endTime)
            {
                // Если вне рабочего времени, показываем предупреждение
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