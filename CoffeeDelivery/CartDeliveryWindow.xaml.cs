using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CoffeeDelivery.AppData;

namespace CoffeeDelivery
{
    public partial class CartDeliveryWindow : Window
    {
        public CartDeliveryWindow()
        {
            InitializeComponent();
            ZoneBox.ItemsSource = AppConnect.DeliveryZones;
            ZoneBox.SelectedIndex = 0;
            RefreshCart();
        }

        private void RefreshCart()
        {
            CartList.ItemsSource = null;
            CartList.ItemsSource = AppConnect.OrderCart;
            CartButton.Content = "Корзина и доставка (" + AppConnect.OrderCart.Sum(x => x.Quantity) + ")";
            decimal sum = AppConnect.OrderCart.Sum(x => x.Product.Price * x.Quantity);
            DeliveryZone zone = ZoneBox.SelectedItem as DeliveryZone;
            TotalText.Text = "Итого: " + (sum + (zone == null ? 0 : zone.DeliveryCost)) + " ₽";
        }

        private void Zone_Changed(object sender, SelectionChangedEventArgs e) { if (IsLoaded) RefreshCart(); }
        private void Plus_Click(object sender, RoutedEventArgs e)
        {
            CartLine line = (sender as Button)?.DataContext as CartLine;
            if (line != null) line.Quantity++;
            RefreshCart();
        }
        private void Minus_Click(object sender, RoutedEventArgs e)
        {
            CartLine line = (sender as Button)?.DataContext as CartLine;
            if (line != null && --line.Quantity <= 0) AppConnect.OrderCart.Remove(line);
            RefreshCart();
        }
        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            CartLine line = (sender as Button)?.DataContext as CartLine;
            if (line != null) AppConnect.OrderCart.Remove(line);
            RefreshCart();
        }

        private void Order_Click(object sender, RoutedEventArgs e)
        {
            DeliveryZone zone = ZoneBox.SelectedItem as DeliveryZone;
            if (AppConnect.OrderCart.Count == 0 || zone == null || string.IsNullOrWhiteSpace(AddressBox.Text))
            {
                MessageBox.Show("Добавьте товары, выберите зону и укажите адрес.");
                return;
            }
            decimal subtotal = AppConnect.OrderCart.Sum(x => x.Product.Price * x.Quantity);
            if (subtotal < zone.MinOrderAmount)
            {
                MessageBox.Show("Минимальная сумма заказа для этой зоны: " + zone.MinOrderAmount + " ₽.");
                return;
            }

            int id = AppConnect.Orders.Count == 0 ? 1 : AppConnect.Orders.Max(o => o.Id) + 1;
            AppConnect.Orders.Add(new CustomerOrder { Id = id, UserId = AppConnect.CurrentUser.Id, ZoneId = zone.Id,
                StatusId = AppConnect.OrderStatuses.First(s => s.Name == "Новый").Id,
                DeliveryAddress = AddressBox.Text.Trim(), Comment = CommentBox.Text.Trim(),
                CreatedAt = DateTime.Now, TotalAmount = subtotal + zone.DeliveryCost });
            foreach (CartLine line in AppConnect.OrderCart)
                AppConnect.OrderItems.Add(new OrderItem { Id = AppConnect.OrderItems.Count + 1, OrderId = id,
                    ProductId = line.Product.Id, Quantity = line.Quantity, PriceAtOrder = line.Product.Price });
            AppConnect.OrderCart.Clear();
            AddressBox.Clear(); CommentBox.Clear(); RefreshCart();
            MessageBox.Show("Заказ оформлен.");
        }

        private void Menu_Click(object sender, RoutedEventArgs e) { WindowNavigation.Open(this, new MenuWindow()); }
        private void Cart_Click(object sender, RoutedEventArgs e) { RefreshCart(); }
        private void Orders_Click(object sender, RoutedEventArgs e) { WindowNavigation.Open(this, new MyOrdersWindow()); }
        private void Logout_Click(object sender, RoutedEventArgs e) { WindowNavigation.Logout(this); }
    }
}
