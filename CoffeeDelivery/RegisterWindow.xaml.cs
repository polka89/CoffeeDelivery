using System;
using System.Windows;

namespace CoffeeDelivery
{
    public partial class RegisterWindow : Window
    {
        private readonly DatabaseService db = new DatabaseService();

        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) || string.IsNullOrWhiteSpace(PhoneBox.Text) ||
                string.IsNullOrWhiteSpace(LoginBox.Text) || string.IsNullOrWhiteSpace(PasswordBox.Password))
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            try
            {
                db.Register(LoginBox.Text.Trim(), PasswordBox.Password, NameBox.Text.Trim(), PhoneBox.Text.Trim());
                MessageBox.Show("Аккаунт создан. Теперь войдите в приложение.");
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Не удалось создать аккаунт");
            }
        }
    }
}
