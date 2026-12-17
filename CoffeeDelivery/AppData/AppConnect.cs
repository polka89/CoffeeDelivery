using System.Collections.Generic;

namespace CoffeeDelivery.AppData
{
    public static class AppConnect
    {
        public static User CurrentUser { get; set; }
        public static Dictionary<int, int> OrderCart { get; } = new Dictionary<int, int>();
        public static Dictionary<int, Product> CartProducts { get; } = new Dictionary<int, Product>();
    }
}
