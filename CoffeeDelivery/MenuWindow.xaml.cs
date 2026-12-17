using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CoffeeDelivery.AppData;

namespace CoffeeDelivery
{
    public partial class MenuWindow : Window
    {
        public MenuWindow()
        {
            InitializeComponent();
            CategoryBox.ItemsSource = new[] { "Все категории" }.Concat(AppConnect.Categories.Select(c => c.Name)).ToList();
            CategoryBox.SelectedIndex = 0;
            ShowProducts();
            UpdateCartButton();
        }

        private void ShowProducts()
        {
            string category = CategoryBox.SelectedItem as string;
            ProductList.ItemsSource = AppConnect.Products.Where(p => p.Available &&
                p.Name.IndexOf(SearchBox.Text ?? "", StringComparison.CurrentCultureIgnoreCase) >= 0 &&
                (category == "Все категории" || p.Category == category)).ToList();
        }

        private void Search_Changed(object sender, TextChangedEventArgs e) { if (IsLoaded) ShowProducts(); }
        private void Category_Changed(object sender, SelectionChangedEventArgs e) { if (IsLoaded && CategoryBox.SelectedItem != null) ShowProducts(); }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            Product product = (sender as Button)?.DataContext as Product;
            if (product == null) return;
            CartLine line = AppConnect.OrderCart.FirstOrDefault(x => x.Product.Id == product.Id);
            if (line == null) AppConnect.OrderCart.Add(new CartLine { Product = product, Quantity = 1 });
            else line.Quantity++;
            UpdateCartButton();
        }

        private void UpdateCartButton()
        {
            int count = AppConnect.OrderCart.Sum(x => x.Quantity);
            CartButton.Content = "Корзина и доставка (" + count + ")";
        }

        private void Menu_Click(object sender, RoutedEventArgs e) { ShowProducts(); }
        private void Cart_Click(object sender, RoutedEventArgs e) { WindowNavigation.Open(this, new CartDeliveryWindow()); }
        private void Orders_Click(object sender, RoutedEventArgs e) { WindowNavigation.Open(this, new MyOrdersWindow()); }
        private void Logout_Click(object sender, RoutedEventArgs e) { WindowNavigation.Logout(this); }
    }
}
