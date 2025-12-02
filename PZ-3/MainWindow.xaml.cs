using PZ_3.Pages;
using System.Windows;
using System.Windows.Controls;

namespace PZ_3
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            FrmMain.Content = new Autho(); // ← Content, а не Navigate
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            FrmMain.GoBack();
        }

        private void FrmMain_ContentRendered(object sender, System.EventArgs e)
        {
            btnBack.Visibility = FrmMain.CanGoBack ? Visibility.Visible : Visibility.Hidden;
        }
    }
}