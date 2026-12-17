using System.Linq;
using System.Windows;
using CoffeeDelivery.AppData;

namespace CoffeeDelivery
{
    public partial class AuthWindow : Window
    {
        public AuthWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            AppConnect.CurrentUser = AppConnect.Users.FirstOrDefault(u =>
                u.Login == LoginBox.Text.Trim() && u.Password == PasswordBox.Password);
            if (AppConnect.CurrentUser == null)
            {
                MessageBox.Show("Проверьте логин и пароль.");
                return;
            }

            new MainWindow().Show();
            Close();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            var window = new RegisterWindow { Owner = this };
            window.ShowDialog();
        }
    }
}
