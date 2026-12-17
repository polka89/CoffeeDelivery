using MySql.Data.MySqlClient; using System; using System.IO; using System.Windows;
namespace CoffeeDelivery { public partial class SettingsWindow:Window {
 string FilePath=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"mysql.settings"); public SettingsWindow(){InitializeComponent();if(File.Exists(FilePath)){var p=File.ReadAllLines(FilePath);if(p.Length>=5){ServerBox.Text=p[0];PortBox.Text=p[1];DatabaseBox.Text=p[2];UserBox.Text=p[3];PasswordBox.Password=p[4];}}}
 string Build(){return "Server="+ServerBox.Text+";Port="+PortBox.Text+";Database="+DatabaseBox.Text+";Uid="+UserBox.Text+";Pwd="+PasswordBox.Password+";CharSet=utf8mb4;";}
 void Save_Click(object s,RoutedEventArgs e){File.WriteAllLines(FilePath,new[]{ServerBox.Text,PortBox.Text,DatabaseBox.Text,UserBox.Text,PasswordBox.Password});DatabaseService.ConnectionString=Build();MessageBox.Show("Настройки сохранены на этом компьютере.");}
 void Test_Click(object s,RoutedEventArgs e){try{using(var c=new MySqlConnection(Build()))c.Open();MessageBox.Show("Подключение успешно.");}catch(Exception ex){MessageBox.Show(ex.Message,"Ошибка подключения");}}
} }
