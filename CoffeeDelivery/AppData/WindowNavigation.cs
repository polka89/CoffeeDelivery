using System.Windows;
using CoffeeDelivery;

namespace CoffeeDelivery.AppData
{
    public static class WindowNavigation
    {
        public static void Open(Window current, Window next)
        {
            next.Show();
            current.Close();
        }

        public static void Logout(Window current)
        {
            AppConnect.CurrentUser = null;
            AppConnect.OrderCart.Clear();
            new AuthWindow().Show();
            current.Close();
        }
    }
}
