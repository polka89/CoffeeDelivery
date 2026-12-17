using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CoffeeDelivery.AppData;

namespace CoffeeDelivery
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            ProductCategoryBox.ItemsSource = AppConnect.Categories;
            UserRoleBox.ItemsSource = AppConnect.Roles;
            OrderStatusBox.ItemsSource = AppConnect.OrderStatuses;
            Load();
        }

        private void Load()
        {
            ProductList.ItemsSource = null; ProductList.ItemsSource = AppConnect.Products;
            CategoryList.ItemsSource = null; CategoryList.ItemsSource = AppConnect.Categories;
            CourierList.ItemsSource = null; CourierList.ItemsSource = AppConnect.Couriers;
            UserList.ItemsSource = AppConnect.Users.Select(u => u.Id + " | " + u.Login + " | " + u.FullName + " | " + u.Phone).ToList();
            OrderList.ItemsSource = AppConnect.Orders.OrderByDescending(o => o.CreatedAt).Select(o =>
                o.Id + " | " + AppConnect.Users.FirstOrDefault(u => u.Id == o.UserId)?.FullName + " | " +
                AppConnect.OrderStatuses.FirstOrDefault(s => s.Id == o.StatusId)?.Name + " | " +
                o.DeliveryAddress + " | " + o.TotalAmount + " ₽").ToList();
            OrderStatusBox.ItemsSource = AppConnect.OrderStatuses;
            OrderCourierBox.ItemsSource = new[] { "0 | не назначен" }.Concat(AppConnect.Couriers.Select(c => c.ToString())).ToList();
            if (OrderStatusBox.Items.Count > 0) OrderStatusBox.SelectedIndex = 0;
            if (OrderCourierBox.Items.Count > 0) OrderCourierBox.SelectedIndex = 0;
        }

        private void ShowSection(ListViewItem section)
        {
            ProductsSection.Visibility = Visibility.Collapsed;
            OrdersSection.Visibility = Visibility.Collapsed;
            DirectorySection.Visibility = Visibility.Collapsed;
            section.Visibility = Visibility.Visible;
        }
        private void ProductsTab_Click(object sender, RoutedEventArgs e) { ShowSection(ProductsSection); }
        private void OrdersTab_Click(object sender, RoutedEventArgs e) { ShowSection(OrdersSection); }
        private void DirectoryTab_Click(object sender, RoutedEventArgs e) { ShowSection(DirectorySection); }
        private void Logout_Click(object sender, RoutedEventArgs e) { WindowNavigation.Logout(this); }

        private void Product_Changed(object sender, SelectionChangedEventArgs e)
        {
            Product p = ProductList.SelectedItem as Product;
            if (p == null) return;
            ProductNameBox.Text = p.Name; ProductDescriptionBox.Text = p.Description;
            ProductPriceBox.Text = p.Price.ToString(); ProductWeightBox.Text = p.Weight.ToString();
            ProductCategoryBox.SelectedItem = AppConnect.Categories.FirstOrDefault(c => c.Id == p.CategoryId);
        }
        private bool ReadProduct(out decimal price, out int weight)
        {
            if (string.IsNullOrWhiteSpace(ProductNameBox.Text) || ProductCategoryBox.SelectedItem == null ||
                !decimal.TryParse(ProductPriceBox.Text, out price) || !int.TryParse(ProductWeightBox.Text, out weight))
            {
                MessageBox.Show("Укажите название, категорию, цену и вес товара.");
                return false;
            }
            return true;
        }
        private void ProductAdd_Click(object sender, RoutedEventArgs e)
        {
            decimal price; int weight; if (!ReadProduct(out price, out weight)) return;
            Category category = (Category)ProductCategoryBox.SelectedItem;
            AppConnect.Products.Add(new Product { Id = AppConnect.Products.Count == 0 ? 1 : AppConnect.Products.Max(p => p.Id) + 1,
                CategoryId = category.Id, Category = category.Name, Name = ProductNameBox.Text.Trim(),
                Description = ProductDescriptionBox.Text.Trim(), Price = price, Weight = weight, Available = true });
            Load();
        }
        private void ProductSave_Click(object sender, RoutedEventArgs e)
        {
            Product p = ProductList.SelectedItem as Product; decimal price; int weight;
            if (p == null || !ReadProduct(out price, out weight)) return;
            Category category = (Category)ProductCategoryBox.SelectedItem;
            p.Name = ProductNameBox.Text.Trim(); p.Description = ProductDescriptionBox.Text.Trim();
            p.Price = price; p.Weight = weight; p.CategoryId = category.Id; p.Category = category.Name; Load();
        }
        private void ProductDelete_Click(object sender, RoutedEventArgs e)
        {
            Product p = ProductList.SelectedItem as Product; if (p == null) return;
            if (AppConnect.OrderItems.Any(i => i.ProductId == p.Id)) { MessageBox.Show("Товар присутствует в заказах."); return; }
            AppConnect.Products.Remove(p); Load();
        }

        private void CategoryAdd_Click(object sender, RoutedEventArgs e)
        {
            string name = CategoryNameBox.Text.Trim();
            if (name.Length == 0 || AppConnect.Categories.Any(c => c.Name == name)) return;
            AppConnect.Categories.Add(new Category { Id = AppConnect.Categories.Count == 0 ? 1 : AppConnect.Categories.Max(c => c.Id) + 1, Name = name }); Load();
        }
        private void CategorySave_Click(object sender, RoutedEventArgs e)
        {
            Category c = CategoryList.SelectedItem as Category; if (c == null || string.IsNullOrWhiteSpace(CategoryNameBox.Text)) return;
            c.Name = CategoryNameBox.Text.Trim();
            foreach (Product p in AppConnect.Products.Where(p => p.CategoryId == c.Id)) p.Category = c.Name;
            Load();
        }
        private void CategoryDelete_Click(object sender, RoutedEventArgs e)
        {
            Category c = CategoryList.SelectedItem as Category; if (c == null) return;
            if (AppConnect.Products.Any(p => p.CategoryId == c.Id)) { MessageBox.Show("Сначала удалите товары этой категории."); return; }
            AppConnect.Categories.Remove(c); Load();
        }

        private void Order_Changed(object sender, SelectionChangedEventArgs e)
        {
            string row = OrderList.SelectedItem as string;
            int id; if (row == null || !int.TryParse(row.Split('|')[0].Trim(), out id)) return;
            CustomerOrder order = AppConnect.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null) return;
            OrderIdBox.Text = id.ToString();
            OrderStatusBox.SelectedItem = AppConnect.OrderStatuses.FirstOrDefault(s => s.Id == order.StatusId);
            OrderCourierBox.SelectedItem = order.CourierId.HasValue
                ? (object)AppConnect.Couriers.FirstOrDefault(c => c.Id == order.CourierId.Value).ToString()
                : "0 | не назначен";
        }
        private void OrderSave_Click(object sender, RoutedEventArgs e)
        {
            int id; if (!int.TryParse(OrderIdBox.Text, out id) || OrderStatusBox.SelectedItem == null || OrderCourierBox.SelectedItem == null) return;
            CustomerOrder order = AppConnect.Orders.FirstOrDefault(o => o.Id == id); if (order == null) return;
            order.StatusId = ((OrderStatus)OrderStatusBox.SelectedItem).Id;
            int courierId = int.Parse(OrderCourierBox.SelectedItem.ToString().Split('|')[0].Trim());
            order.CourierId = courierId == 0 ? (int?)null : courierId; Load();
        }
        private void OrderDelete_Click(object sender, RoutedEventArgs e)
        {
            int id; if (!int.TryParse(OrderIdBox.Text, out id)) return;
            AppConnect.OrderItems.Where(i => i.OrderId == id).ToList().ForEach(i => AppConnect.OrderItems.Remove(i));
            AppConnect.Reviews.Where(r => r.OrderId == id).ToList().ForEach(r => AppConnect.Reviews.Remove(r));
            CustomerOrder order = AppConnect.Orders.FirstOrDefault(o => o.Id == id);
            if (order != null) AppConnect.Orders.Remove(order);
            Load();
        }

        private void Courier_Changed(object sender, SelectionChangedEventArgs e)
        {
            Courier c = CourierList.SelectedItem as Courier; if (c == null) return;
            CourierNameBox.Text = c.FullName; CourierPhoneBox.Text = c.Phone; CourierTransportBox.Text = c.TransportType;
        }
        private void CourierAdd_Click(object sender, RoutedEventArgs e)
        {
            AppConnect.Couriers.Add(new Courier { Id = AppConnect.Couriers.Count == 0 ? 1 : AppConnect.Couriers.Max(c => c.Id) + 1,
                FullName = CourierNameBox.Text.Trim(), Phone = CourierPhoneBox.Text.Trim(),
                TransportType = CourierTransportBox.Text.Trim(), IsActive = true }); Load();
        }
        private void CourierSave_Click(object sender, RoutedEventArgs e)
        {
            Courier c = CourierList.SelectedItem as Courier; if (c == null) return;
            c.FullName = CourierNameBox.Text.Trim(); c.Phone = CourierPhoneBox.Text.Trim();
            c.TransportType = CourierTransportBox.Text.Trim(); Load();
        }
        private void CourierDelete_Click(object sender, RoutedEventArgs e)
        {
            Courier c = CourierList.SelectedItem as Courier; if (c == null) return;
            foreach (CustomerOrder o in AppConnect.Orders.Where(o => o.CourierId == c.Id)) o.CourierId = null;
            AppConnect.Couriers.Remove(c); Load();
        }

        private void User_Changed(object sender, SelectionChangedEventArgs e)
        {
            int id = SelectedId(UserList); User u = AppConnect.Users.FirstOrDefault(x => x.Id == id); if (u == null) return;
            UserLoginBox.Text = u.Login; UserPasswordBox.Password = u.Password; UserNameBox.Text = u.FullName;
            UserPhoneBox.Text = u.Phone; UserRoleBox.SelectedItem = AppConnect.Roles.FirstOrDefault(r => r.Id == u.RoleId);
        }
        private int SelectedId(ListView list)
        {
            string row = list.SelectedItem == null ? "" : list.SelectedItem.ToString();
            int id; return int.TryParse(row.Split('|')[0].Trim(), out id) ? id : 0;
        }
        private void UserAdd_Click(object sender, RoutedEventArgs e)
        {
            if (UserRoleBox.SelectedItem == null || string.IsNullOrWhiteSpace(UserLoginBox.Text) ||
                AppConnect.Users.Any(u => u.Login == UserLoginBox.Text.Trim())) return;
            AppConnect.Users.Add(new User { Id = AppConnect.Users.Max(u => u.Id) + 1, Login = UserLoginBox.Text.Trim(),
                Password = UserPasswordBox.Password, FullName = UserNameBox.Text.Trim(), Phone = UserPhoneBox.Text.Trim(),
                RoleId = ((Role)UserRoleBox.SelectedItem).Id }); Load();
        }
        private void UserSave_Click(object sender, RoutedEventArgs e)
        {
            User u = AppConnect.Users.FirstOrDefault(x => x.Id == SelectedId(UserList));
            if (u == null || UserRoleBox.SelectedItem == null) return;
            if (AppConnect.Users.Any(x => x.Id != u.Id && x.Login == UserLoginBox.Text.Trim()))
            {
                MessageBox.Show("Такой логин уже используется.");
                return;
            }
            u.Login = UserLoginBox.Text.Trim(); u.Password = UserPasswordBox.Password;
            u.FullName = UserNameBox.Text.Trim(); u.Phone = UserPhoneBox.Text.Trim();
            u.RoleId = ((Role)UserRoleBox.SelectedItem).Id; Load();
        }
        private void UserDelete_Click(object sender, RoutedEventArgs e)
        {
            User u = AppConnect.Users.FirstOrDefault(x => x.Id == SelectedId(UserList));
            if (u == null || u.RoleId == 1 || u.Id == AppConnect.CurrentUser.Id) return;
            foreach (CustomerOrder o in AppConnect.Orders.Where(o => o.UserId == u.Id).ToList())
            {
                AppConnect.OrderItems.Where(i => i.OrderId == o.Id).ToList().ForEach(i => AppConnect.OrderItems.Remove(i));
                AppConnect.Reviews.Where(r => r.OrderId == o.Id).ToList().ForEach(r => AppConnect.Reviews.Remove(r));
                AppConnect.Orders.Remove(o);
            }
            AppConnect.Users.Remove(u); Load();
        }
    }
}
