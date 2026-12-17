using System;
using System.Windows;
using CoffeeDelivery.AppData;

namespace CoffeeDelivery
{
    public partial class AuthWindow : Window
    {
        private readonly DatabaseService db = new DatabaseService();

        public AuthWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                AppConnect.CurrentUser = db.Login(LoginBox.Text, PasswordBox.Password);
                if (AppConnect.CurrentUser == null)
                {
                    MessageBox.Show("Проверьте логин и пароль.");
                    return;
                }

                new MainWindow().Show();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка подключения");
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            var window = new RegisterWindow { Owner = this };
            window.ShowDialog();
        }
    }
}
