using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CoffeeDelivery.AppData;

namespace CoffeeDelivery
{
    public partial class MainWindow : Window
    {
        private List<Product> visibleProducts = new List<Product>();

        public MainWindow()
        {
            InitializeComponent();
            Welcome.Text = "☕ Здравствуйте, " + AppConnect.CurrentUser.FullName +
                (AppConnect.CurrentUser.RoleId == 1 ? " — администратор" : "");
            AdminPanel.Visibility = AppConnect.CurrentUser.RoleId == 1 ? Visibility.Visible : Visibility.Collapsed;
            CategoryBox.ItemsSource = new[] { "Все категории" }.Concat(AppConnect.Categories.Select(c => c.Name)).ToList();
            AdminCategoryBox.ItemsSource = AppConnect.Categories.Select(c => c.Name).ToList();
            ZoneBox.ItemsSource = AppConnect.DeliveryZones;
            ZoneBox.SelectedIndex = 0;
            StatusAdminBox.ItemsSource = AppConnect.OrderStatuses;
            StatusAdminBox.SelectedIndex = 0;
            NewUserRole.ItemsSource = AppConnect.Roles.Select(r => r.Id + " | " + r.Name).ToList();
            NewUserRole.SelectedIndex = 1;
            RefreshCourierChoices();
            Load();
        }

        private void Load()
        {
            string search = SearchBox.Text.Trim();
            string category = CategoryBox.SelectedItem as string;
            visibleProducts = AppConnect.Products.Where(p => p.Available &&
                p.Name.IndexOf(search, StringComparison.CurrentCultureIgnoreCase) >= 0 &&
                (string.IsNullOrEmpty(category) || category == "Все категории" || p.Category == category)).ToList();
            ProductList.ItemsSource = visibleProducts;
            OrderList.ItemsSource = AppConnect.Orders.Where(o => o.UserId == AppConnect.CurrentUser.Id)
                .OrderByDescending(o => o.Id).Select(FormatOrder).ToList();

            if (AppConnect.CurrentUser.RoleId == 1)
            {
                AdminOrders.ItemsSource = AppConnect.Orders.OrderByDescending(o => o.Id).Select(FormatOrder).ToList();
                CategoryAdminList.ItemsSource = AppConnect.Categories.Select(c => c.Name).ToList();
                CourierAdminList.ItemsSource = AppConnect.Couriers;
                UserAdminList.ItemsSource = AppConnect.Users.Select(u => u.Id + " | " + u.Login + " | " + u.FullName + " | " + u.Phone).ToList();
                RefreshCourierChoices();
            }
        }

        private static string FormatOrder(CustomerOrder order)
        {
            string user = AppConnect.Users.FirstOrDefault(u => u.Id == order.UserId)?.FullName ?? "Пользователь удалён";
            string zone = AppConnect.DeliveryZones.FirstOrDefault(z => z.Id == order.ZoneId)?.DistrictName ?? "Зона удалена";
            string status = AppConnect.OrderStatuses.FirstOrDefault(s => s.Id == order.StatusId)?.Name ?? "Неизвестен";
            string courier = AppConnect.Couriers.FirstOrDefault(c => c.Id == order.CourierId)?.FullName ?? "не назначен";
            return order.Id + " | " + user + " | " + status + " | " + zone + " | " + order.DeliveryAddress +
                " | " + order.CreatedAt.ToString("dd.MM HH:mm") + " | " + order.TotalAmount + " ₽ | Курьер: " + courier;
        }

        private void RefreshCourierChoices()
        {
            CourierAdminBox.ItemsSource = new[] { "0 | не назначен" }
                .Concat(AppConnect.Couriers.Select(c => c.ToString())).ToList();
            if (CourierAdminBox.Items.Count > 0) CourierAdminBox.SelectedIndex = 0;
        }

        private void Refresh_Click(object sender, RoutedEventArgs e) { Load(); }
        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded && CategoryBox.SelectedItem != null) Load();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            Product product = ProductList.SelectedItem as Product;
            if (product == null) { MessageBox.Show("Выберите товар в меню."); return; }
            CartLine line = AppConnect.OrderCart.FirstOrDefault(x => x.Product.Id == product.Id);
            if (line == null)
            {
                line = new CartLine { Product = product, Quantity = 0 };
                AppConnect.OrderCart.Add(line);
            }
            line.Quantity++;
            CartList.ItemsSource = null;
            CartList.ItemsSource = AppConnect.OrderCart;
        }

        private void Order_Click(object sender, RoutedEventArgs e)
        {
            if (AppConnect.OrderCart.Count == 0 || ZoneBox.SelectedItem == null || string.IsNullOrWhiteSpace(AddressBox.Text))
            {
                MessageBox.Show("Добавьте товары, выберите зону и укажите адрес.");
                return;
            }

            DeliveryZone zone = ZoneBox.SelectedItem as DeliveryZone;
            decimal subtotal = AppConnect.OrderCart.Sum(x => x.Product.Price * x.Quantity);
            if (subtotal < zone.MinOrderAmount)
            {
                MessageBox.Show("Минимальная сумма заказа для этой зоны: " + zone.MinOrderAmount + " ₽.");
                return;
            }

            int orderId = AppConnect.Orders.Count == 0 ? 1 : AppConnect.Orders.Max(o => o.Id) + 1;
            AppConnect.Orders.Add(new CustomerOrder
            {
                Id = orderId, UserId = AppConnect.CurrentUser.Id, ZoneId = zone.Id,
                StatusId = AppConnect.OrderStatuses.First(s => s.Name == "Новый").Id,
                DeliveryAddress = AddressBox.Text.Trim(), CreatedAt = DateTime.Now,
                TotalAmount = subtotal + zone.DeliveryCost, Comment = CommentBox.Text.Trim()
            });
            foreach (CartLine line in AppConnect.OrderCart)
            {
                AppConnect.OrderItems.Add(new OrderItem
                {
                    Id = AppConnect.OrderItems.Count + 1, OrderId = orderId,
                    ProductId = line.Product.Id, Quantity = line.Quantity, PriceAtOrder = line.Product.Price
                });
            }
            AppConnect.OrderCart.Clear();
            CartList.ItemsSource = null;
            AddressBox.Clear();
            CommentBox.Clear();
            Load();
            MessageBox.Show("Заказ оформлен!");
        }

        private void AdminAdd_Click(object sender, RoutedEventArgs e)
        {
            if (AdminCategoryBox.SelectedItem == null) return;
            decimal price; int weight;
            if (string.IsNullOrWhiteSpace(NewProductBox.Text) || !decimal.TryParse(PriceBox.Text, out price) ||
                !int.TryParse(WeightBox.Text, out weight))
            {
                MessageBox.Show("Укажите название, цену и вес товара.");
                return;
            }
            Category category = AppConnect.Categories.First(c => c.Name == AdminCategoryBox.SelectedItem.ToString());
            AppConnect.Products.Add(new Product { Id = NextProductId(), CategoryId = category.Id, Category = category.Name,
                Name = NewProductBox.Text.Trim(), Description = "Добавлено администратором", Price = price, Weight = weight, Available = true });
            Load();
        }

        private int NextProductId() { return AppConnect.Products.Count == 0 ? 1 : AppConnect.Products.Max(p => p.Id) + 1; }

        private void AdminDelete_Click(object sender, RoutedEventArgs e)
        {
            Product product = ProductList.SelectedItem as Product;
            if (product == null) return;
            if (AppConnect.OrderItems.Any(i => i.ProductId == product.Id))
            {
                MessageBox.Show("Товар уже входит в заказ. Удалите его из позиций заказов перед удалением.");
                return;
            }
            AppConnect.Products.Remove(product);
            Load();
        }

        private void ProductEdit_Click(object sender, RoutedEventArgs e)
        {
            Product product = ProductList.SelectedItem as Product;
            decimal price; int weight;
            if (product == null || AdminCategoryBox.SelectedItem == null ||
                !decimal.TryParse(EditProductPrice.Text, out price) || !int.TryParse(EditProductWeight.Text, out weight))
            {
                MessageBox.Show("Выберите товар и укажите его название, цену, вес и категорию.");
                return;
            }
            Category category = AppConnect.Categories.First(c => c.Name == AdminCategoryBox.SelectedItem.ToString());
            product.Name = EditProductName.Text.Trim();
            product.Price = price;
            product.Weight = weight;
            product.CategoryId = category.Id;
            product.Category = category.Name;
            Load();
        }

        private void CategoryAdd_Click(object sender, RoutedEventArgs e)
        {
            string name = NewCategoryBox.Text.Trim();
            if (name.Length == 0 || AppConnect.Categories.Any(c => c.Name == name)) return;
            AppConnect.Categories.Add(new Category { Id = AppConnect.Categories.Count == 0 ? 1 : AppConnect.Categories.Max(c => c.Id) + 1, Name = name });
            RefreshCategories();
        }

        private void CategoryEdit_Click(object sender, RoutedEventArgs e)
        {
            Category category = SelectedCategory();
            if (category == null || string.IsNullOrWhiteSpace(EditCategoryBox.Text)) return;
            category.Name = EditCategoryBox.Text.Trim();
            foreach (Product product in AppConnect.Products.Where(p => p.CategoryId == category.Id)) product.Category = category.Name;
            RefreshCategories();
        }

        private void CategoryDelete_Click(object sender, RoutedEventArgs e)
        {
            Category category = SelectedCategory();
            if (category == null) return;
            if (AppConnect.Products.Any(p => p.CategoryId == category.Id)) { MessageBox.Show("Сначала удалите товары этой категории."); return; }
            AppConnect.Categories.Remove(category);
            RefreshCategories();
        }

        private Category SelectedCategory()
        {
            string name = CategoryAdminList.SelectedItem as string;
            return AppConnect.Categories.FirstOrDefault(c => c.Name == name);
        }

        private void RefreshCategories()
        {
            CategoryBox.ItemsSource = new[] { "Все категории" }.Concat(AppConnect.Categories.Select(c => c.Name)).ToList();
            CategoryBox.SelectedIndex = 0;
            AdminCategoryBox.ItemsSource = AppConnect.Categories.Select(c => c.Name).ToList();
            Load();
        }

        private void CourierAdd_Click(object sender, RoutedEventArgs e)
        {
            AppConnect.Couriers.Add(new Courier { Id = AppConnect.Couriers.Count == 0 ? 1 : AppConnect.Couriers.Max(c => c.Id) + 1,
                FullName = CourierNameBox.Text.Trim(), Phone = CourierPhoneBox.Text.Trim(),
                TransportType = CourierTransportBox.Text.Trim(), IsActive = true });
            Load();
        }

        private int SelectedId(ListView list)
        {
            string value = list.SelectedItem == null ? "" : list.SelectedItem.ToString();
            int id; return int.TryParse(value.Split('|')[0].Trim(), out id) ? id : 0;
        }

        private void CourierEdit_Click(object sender, RoutedEventArgs e)
        {
            int id = SelectedId(CourierAdminList);
            Courier courier = AppConnect.Couriers.FirstOrDefault(c => c.Id == id);
            if (courier == null) return;
            courier.FullName = EditCourierName.Text.Trim(); courier.Phone = EditCourierPhone.Text.Trim();
            courier.TransportType = EditCourierTransport.Text.Trim(); Load();
        }

        private void CourierDelete_Click(object sender, RoutedEventArgs e)
        {
            int id = SelectedId(CourierAdminList);
            Courier courier = AppConnect.Couriers.FirstOrDefault(c => c.Id == id);
            if (courier == null) return;
            foreach (CustomerOrder order in AppConnect.Orders.Where(o => o.CourierId == id)) order.CourierId = null;
            AppConnect.Couriers.Remove(courier); Load();
        }

        private void UserAdd_Click(object sender, RoutedEventArgs e)
        {
            int roleId = int.Parse(NewUserRole.SelectedItem.ToString().Split('|')[0].Trim());
            if (AppConnect.Users.Any(u => u.Login == NewUserLogin.Text.Trim())) { MessageBox.Show("Такой логин уже используется."); return; }
            AppConnect.Users.Add(new User { Id = AppConnect.Users.Max(u => u.Id) + 1, Login = NewUserLogin.Text.Trim(),
                Password = NewUserPassword.Text, FullName = NewUserName.Text.Trim(), Phone = NewUserPhone.Text.Trim(), RoleId = roleId });
            Load();
        }

        private void UserEdit_Click(object sender, RoutedEventArgs e)
        {
            int id = SelectedId(UserAdminList); User user = AppConnect.Users.FirstOrDefault(u => u.Id == id);
            if (user == null || user.RoleId == 1) return;
            user.Login = EditUserLogin.Text.Trim(); user.FullName = EditUserName.Text.Trim(); user.Phone = EditUserPhone.Text.Trim(); Load();
        }

        private void UserPassword_Click(object sender, RoutedEventArgs e)
        {
            int id = SelectedId(UserAdminList); User user = AppConnect.Users.FirstOrDefault(u => u.Id == id);
            if (user != null && user.RoleId != 1) user.Password = EditUserPassword.Text;
            Load();
        }

        private void UserDelete_Click(object sender, RoutedEventArgs e)
        {
            int id = SelectedId(UserAdminList);
            User user = AppConnect.Users.FirstOrDefault(u => u.Id == id);
            if (user == null || user.RoleId == 1 || user.Id == AppConnect.CurrentUser.Id) return;
            foreach (CustomerOrder order in AppConnect.Orders.Where(o => o.UserId == id).ToList()) RemoveOrder(order.Id);
            AppConnect.Users.Remove(user); Load();
        }

        private void OrderUpdate_Click(object sender, RoutedEventArgs e)
        {
            int id, courierId = int.Parse(CourierAdminBox.SelectedItem.ToString().Split('|')[0].Trim());
            if (!int.TryParse(OrderIdBox.Text, out id) || StatusAdminBox.SelectedItem == null) return;
            CustomerOrder order = AppConnect.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null) return;
            order.StatusId = ((OrderStatus)StatusAdminBox.SelectedItem).Id;
            order.CourierId = courierId == 0 ? (int?)null : courierId; Load();
        }

        private void OrderDelete_Click(object sender, RoutedEventArgs e)
        {
            int id; if (!int.TryParse(OrderIdBox.Text, out id)) return;
            RemoveOrder(id); Load();
        }

        private void RemoveOrder(int id)
        {
            AppConnect.OrderItems.Where(i => i.OrderId == id).ToList().ForEach(i => AppConnect.OrderItems.Remove(i));
            AppConnect.Reviews.Where(r => r.OrderId == id).ToList().ForEach(r => AppConnect.Reviews.Remove(r));
            CustomerOrder order = AppConnect.Orders.FirstOrDefault(o => o.Id == id);
            if (order != null) AppConnect.Orders.Remove(order);
        }
    }
}
