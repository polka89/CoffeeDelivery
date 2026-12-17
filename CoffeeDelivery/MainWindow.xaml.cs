using System; using System.Collections.Generic; using System.Linq; using System.Windows; using System.Windows.Controls;
namespace CoffeeDelivery
{
 public partial class MainWindow:Window
 {
  DatabaseService db=new DatabaseService(); User user; List<Product> products=new List<Product>(); List<string> categories=new List<string>(); Dictionary<int,int> cart=new Dictionary<int,int>();
  public MainWindow(User current){InitializeComponent();user=current;Welcome.Text="☕ Здравствуйте, "+user.FullName+(user.RoleId==1?" — администратор":"");AdminPanel.Visibility=user.RoleId==1?Visibility.Visible:Visibility.Collapsed;try{categories=db.Categories();CategoryBox.ItemsSource=categories;CategoryBox.SelectedIndex=0;AdminCategoryBox.ItemsSource=categories.Skip(1).ToList();AdminCategoryBox.SelectedIndex=0;ZoneBox.ItemsSource=db.Zones();if(ZoneBox.Items.Count>0)ZoneBox.SelectedIndex=0;Load();}catch(Exception ex){MessageBox.Show(ex.Message,"Ошибка базы данных");}}
  void Load(){int cat=CategoryBox.SelectedIndex;products=db.Products(SearchBox.Text,cat<=0?0:cat);ProductList.ItemsSource=products;OrderList.ItemsSource=db.Orders(user.Id,false);if(user.RoleId==1)AdminOrders.ItemsSource=db.Orders(user.Id,true);}
  void Refresh_Click(object s,RoutedEventArgs e){try{Load();}catch(Exception ex){MessageBox.Show(ex.Message);}} void Filter_Changed(object s,SelectionChangedEventArgs e){if(IsLoaded&&CategoryBox.SelectedIndex>=0)Refresh_Click(s,e);}
  void Settings_Click(object s,RoutedEventArgs e){new SettingsWindow().ShowDialog();}
  void Add_Click(object s,RoutedEventArgs e){var p=ProductList.SelectedItem as Product;if(p==null){MessageBox.Show("Выберите товар в меню.");return;}if(!cart.ContainsKey(p.Id))cart[p.Id]=0;cart[p.Id]++;CartList.ItemsSource=null;CartList.ItemsSource=cart.Keys.Select(id=>products.First(x=>x.Id==id)).ToList();}
  void Order_Click(object s,RoutedEventArgs e){try{if(cart.Count==0||ZoneBox.SelectedItem==null||string.IsNullOrWhiteSpace(AddressBox.Text)){MessageBox.Show("Добавьте товары, выберите зону и укажите адрес.");return;}int zone=int.Parse(ZoneBox.SelectedItem.ToString().Split('|')[0]);db.PlaceOrder(user.Id,zone,AddressBox.Text,CommentBox.Text,cart,products);cart.Clear();CartList.ItemsSource=null;Load();MessageBox.Show("Заказ оформлен!");}catch(Exception ex){MessageBox.Show(ex.Message,"Не удалось оформить заказ");}}
  void AdminAdd_Click(object s,RoutedEventArgs e){try{db.AddDemoProduct(NewProductBox.Text,decimal.Parse(PriceBox.Text),int.Parse(WeightBox.Text),AdminCategoryBox.SelectedIndex+1);Load();}catch(Exception ex){MessageBox.Show(ex.Message,"Проверьте название, цену и вес");}}
  void AdminDelete_Click(object s,RoutedEventArgs e){var p=ProductList.SelectedItem as Product;if(p==null)return;try{db.DeleteProduct(p.Id);Load();}catch(Exception ex){MessageBox.Show("Нельзя удалить товар, который уже входит в заказ. "+ex.Message);}}
  void CategoryAdd_Click(object s,RoutedEventArgs e){try{db.AddCategory(NewCategoryBox.Text);categories=db.Categories();CategoryBox.ItemsSource=categories;AdminCategoryBox.ItemsSource=categories.Skip(1).ToList();}catch(Exception ex){MessageBox.Show(ex.Message);}}
  void CourierAdd_Click(object s,RoutedEventArgs e){try{db.AddCourier(CourierNameBox.Text,CourierPhoneBox.Text,CourierTransportBox.Text);MessageBox.Show("Курьер добавлен.");}catch(Exception ex){MessageBox.Show(ex.Message);}}
 }
}
