using PZ_3.Model; // ← Важно: ваше пространство имён
using System.Windows.Controls;

namespace PZ_3.Pages
{
    public partial class Client : Page
    {
        public Client()
        {
            InitializeComponent();
        }

        // Конструктор, который принимает 2 аргумента (нужен для авторизации)
        public Client(UserAcc user, string role)
        {
            InitializeComponent();
            // Здесь можно использовать user и role, если нужно
        }
    }
}