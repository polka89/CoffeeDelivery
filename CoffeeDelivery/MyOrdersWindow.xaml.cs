using System.Linq;
using System.Windows;
using CoffeeDelivery.AppData;

namespace CoffeeDelivery
{
    public partial class MyOrdersWindow : Window
    {
        public MyOrdersWindow()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders()
        {
            CartButton.Content = "Корзина и доставка (" + AppConnect.OrderCart.Sum(x => x.Quantity) + ")";
            OrdersList.ItemsSource = AppConnect.Orders.Where(o => o.UserId == AppConnect.CurrentUser.Id)
                .OrderByDescending(o => o.CreatedAt).Select(o => new OrderSummary
                {
                    Date = o.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
                    Products = string.Join(", ", AppConnect.OrderItems.Where(i => i.OrderId == o.Id)
                        .Select(i => AppConnect.Products.FirstOrDefault(p => p.Id == i.ProductId)?.Name + " × " + i.Quantity)),
                    Address = o.DeliveryAddress,
                    Amount = o.TotalAmount + " ₽",
                    Status = AppConnect.OrderStatuses.FirstOrDefault(s => s.Id == o.StatusId)?.Name ?? "Неизвестен"
                }).ToList();
        }

        private void Menu_Click(object sender, RoutedEventArgs e) { WindowNavigation.Open(this, new MenuWindow()); }
        private void Cart_Click(object sender, RoutedEventArgs e) { WindowNavigation.Open(this, new CartDeliveryWindow()); }
        private void Orders_Click(object sender, RoutedEventArgs e) { LoadOrders(); }
        private void Logout_Click(object sender, RoutedEventArgs e) { WindowNavigation.Logout(this); }
    }
}
