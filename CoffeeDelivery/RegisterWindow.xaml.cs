using System.Linq;
using System.Windows;
using CoffeeDelivery.AppData;

namespace CoffeeDelivery
{
    public partial class RegisterWindow : Window
    {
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

            int digitCount = PhoneBox.Text.Count(char.IsDigit);
            if (digitCount != 11)
            {
                MessageBox.Show("Телефон должен содержать ровно 11 цифр");
                return;
            }
            if (PasswordBox.Password.Length < 8)
            {
                MessageBox.Show("Пароль должен содержать минимум 8 символов");
                return;
            }

            if (AppConnect.Users.Any(u => u.Login == LoginBox.Text.Trim()))
            {
                MessageBox.Show("Такой логин уже используется.");
                return;
            }

            AppConnect.Users.Add(new User
            {
                Id = AppConnect.Users.Max(u => u.Id) + 1,
                Login = LoginBox.Text.Trim(),
                Password = PasswordBox.Password,
                FullName = NameBox.Text.Trim(),
                Phone = PhoneBox.Text.Trim(),
                RoleId = AppConnect.Roles.First(r => r.Name == "Пользователь").Id
            });
            MessageBox.Show("Аккаунт создан. Теперь войдите в приложение.");
            DialogResult = true;
            Close();
        }
    }
}
