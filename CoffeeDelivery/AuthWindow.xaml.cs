using System;
using System.IO;
using System.Windows;
namespace CoffeeDelivery
{
 public partial class AuthWindow : Window
 {
  DatabaseService db=new DatabaseService(); public AuthWindow(){InitializeComponent();}
  void Login_Click(object s,RoutedEventArgs e){try{var u=db.Login(LoginBox.Text,PasswordBox.Password);if(u==null){MessageBox.Show("Проверьте логин и пароль.");return;}new MainWindow(u).Show();Close();}catch(Exception ex){MessageBox.Show(ex.Message,"Ошибка подключения");}}
  void Register_Click(object s,RoutedEventArgs e){try{db.Register(NewLoginBox.Text,NewPasswordBox.Password,NameBox.Text,PhoneBox.Text);MessageBox.Show("Регистрация завершена. Теперь войдите.");}catch(Exception ex){MessageBox.Show(ex.Message,"Не удалось зарегистрироваться");}}
  void Settings_Click(object s,RoutedEventArgs e){new SettingsWindow().ShowDialog();}
  void Deploy_Click(object s,RoutedEventArgs e){try{var path=Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"..","..","..","database","coffee_delivery_mysql.sql"));db.Deploy(path);MessageBox.Show("База coffee_delivery создана и заполнена.");}catch(Exception ex){MessageBox.Show(ex.Message,"Не удалось развернуть базу");}}
 }
}
