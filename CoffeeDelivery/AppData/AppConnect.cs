using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace CoffeeDelivery.AppData
{
    public static class AppConnect
    {
        // Здесь подключается модель БД пользователя: вместо демонстрационных коллекций можно использовать его DbContext.
        public static User CurrentUser { get; set; }
        public static ObservableCollection<Role> Roles { get; } = new ObservableCollection<Role>();
        public static ObservableCollection<User> Users { get; } = new ObservableCollection<User>();
        public static ObservableCollection<Category> Categories { get; } = new ObservableCollection<Category>();
        public static ObservableCollection<Product> Products { get; } = new ObservableCollection<Product>();
        public static ObservableCollection<Courier> Couriers { get; } = new ObservableCollection<Courier>();
        public static ObservableCollection<DeliveryZone> DeliveryZones { get; } = new ObservableCollection<DeliveryZone>();
        public static ObservableCollection<OrderStatus> OrderStatuses { get; } = new ObservableCollection<OrderStatus>();
        public static ObservableCollection<CustomerOrder> Orders { get; } = new ObservableCollection<CustomerOrder>();
        public static ObservableCollection<OrderItem> OrderItems { get; } = new ObservableCollection<OrderItem>();
        public static ObservableCollection<Review> Reviews { get; } = new ObservableCollection<Review>();
        public static ObservableCollection<CartLine> OrderCart { get; } = new ObservableCollection<CartLine>();

        static AppConnect()
        {
            Roles.Add(new Role { Id = 1, Name = "Админ" });
            Roles.Add(new Role { Id = 2, Name = "Пользователь" });
            Users.Add(new User { Id = 1, Login = "admin", Password = "admin123", FullName = "Александр Воронцов", Phone = "+7-900-100-01-01", RoleId = 1 });
            Users.Add(new User { Id = 2, Login = "user", Password = "user123", FullName = "Мария Соколова", Phone = "+7-900-100-01-02", RoleId = 2 });
            Users.Add(new User { Id = 3, Login = "ivanov", Password = "coffee3", FullName = "Екатерина Иванова", Phone = "+7-900-100-01-03", RoleId = 2 });
            Users.Add(new User { Id = 4, Login = "petrov", Password = "coffee4", FullName = "Дмитрий Петров", Phone = "+7-900-100-01-04", RoleId = 2 });
            Users.Add(new User { Id = 5, Login = "smirnova", Password = "coffee5", FullName = "Анна Смирнова", Phone = "+7-900-100-01-05", RoleId = 2 });

            Categories.Add(new Category { Id = 1, Name = "Кофе" });
            Categories.Add(new Category { Id = 2, Name = "Десерты" });
            Categories.Add(new Category { Id = 3, Name = "Выпечка" });
            Categories.Add(new Category { Id = 4, Name = "Завтраки" });
            Categories.Add(new Category { Id = 5, Name = "Напитки" });
            AddProduct(1, "Капучино", "Эспрессо с молочной пеной", 220, 250);
            AddProduct(1, "Латте", "Нежный кофе с молоком", 250, 300);
            AddProduct(1, "Американо", "Эспрессо и горячая вода", 170, 200);
            AddProduct(1, "Раф ванильный", "Сливочный кофе с ванилью", 290, 300);
            AddProduct(1, "Флэт уайт", "Двойной эспрессо с молоком", 260, 220);
            AddProduct(2, "Чизкейк", "Творожный десерт с ягодами", 280, 130);
            AddProduct(2, "Медовик", "Нежные медовые коржи", 240, 140);
            AddProduct(3, "Круассан", "Слоёная выпечка", 160, 90);
            AddProduct(4, "Сырники", "Со сметаной и ягодным соусом", 320, 220);
            AddProduct(5, "Морс ягодный", "Домашний ягодный морс", 130, 300);

            Couriers.Add(new Courier { Id = 1, FullName = "Илья Кузнецов", Phone = "+7-900-200-01-01", TransportType = "Велосипед", IsActive = true });
            Couriers.Add(new Courier { Id = 2, FullName = "Ольга Морозова", Phone = "+7-900-200-01-02", TransportType = "Пешком", IsActive = true });
            Couriers.Add(new Courier { Id = 3, FullName = "Павел Волков", Phone = "+7-900-200-01-03", TransportType = "Автомобиль", IsActive = true });
            Couriers.Add(new Courier { Id = 4, FullName = "Елена Новикова", Phone = "+7-900-200-01-04", TransportType = "Велосипед", IsActive = true });
            Couriers.Add(new Courier { Id = 5, FullName = "Роман Фёдоров", Phone = "+7-900-200-01-05", TransportType = "Самокат", IsActive = true });
            DeliveryZones.Add(new DeliveryZone { Id = 1, DistrictName = "Центральный", DeliveryCost = 99, MinOrderAmount = 400 });
            DeliveryZones.Add(new DeliveryZone { Id = 2, DistrictName = "Северный", DeliveryCost = 149, MinOrderAmount = 500 });
            DeliveryZones.Add(new DeliveryZone { Id = 3, DistrictName = "Южный", DeliveryCost = 129, MinOrderAmount = 450 });
            DeliveryZones.Add(new DeliveryZone { Id = 4, DistrictName = "Западный", DeliveryCost = 179, MinOrderAmount = 600 });
            DeliveryZones.Add(new DeliveryZone { Id = 5, DistrictName = "Восточный", DeliveryCost = 159, MinOrderAmount = 500 });
            OrderStatuses.Add(new OrderStatus { Id = 1, Name = "Новый" });
            OrderStatuses.Add(new OrderStatus { Id = 2, Name = "Готовится" });
            OrderStatuses.Add(new OrderStatus { Id = 3, Name = "В пути" });
            OrderStatuses.Add(new OrderStatus { Id = 4, Name = "Доставлен" });
            OrderStatuses.Add(new OrderStatus { Id = 5, Name = "Отменён" });

            AddOrder(1, 1, "ул. Тёплая, д. 5, кв. 12", 539, "Позвонить у подъезда", 1, 1, 1, 2);
            AddOrder(2, 2, "пр-т Солнечный, д. 18", 679, "", 2, 2, 2, 1);
            OrderItems.Add(new OrderItem { Id = OrderItems.Count + 1, OrderId = 2, ProductId = 6, Quantity = 1, PriceAtOrder = Products.First(p => p.Id == 6).Price });
            AddOrder(3, 3, "ул. Лесная, д. 7", 629, "Без сахара", 3, 3, 3, 2);
            OrderItems.Add(new OrderItem { Id = OrderItems.Count + 1, OrderId = 3, ProductId = 8, Quantity = 1, PriceAtOrder = Products.First(p => p.Id == 8).Price });
            AddOrder(4, 4, "ул. Речная, д. 21", 949, "Оставить у двери", 4, 4, 9, 2);
            OrderItems.Add(new OrderItem { Id = OrderItems.Count + 1, OrderId = 4, ProductId = 10, Quantity = 1, PriceAtOrder = Products.First(p => p.Id == 10).Price });
            AddOrder(5, 5, "ул. Парковая, д. 3", 689, "", 1, 5, 4, 1);
            OrderItems.Add(new OrderItem { Id = OrderItems.Count + 1, OrderId = 5, ProductId = 7, Quantity = 1, PriceAtOrder = Products.First(p => p.Id == 7).Price });
            Reviews.Add(new Review { Id = 1, OrderId = 1, UserId = 2, Rating = 5, Comment = "Кофе приехал горячим", CreatedAt = DateTime.Today.AddDays(-4) });
            Reviews.Add(new Review { Id = 2, OrderId = 2, UserId = 3, Rating = 4, Comment = "Вкусный завтрак", CreatedAt = DateTime.Today.AddDays(-3) });
            Reviews.Add(new Review { Id = 3, OrderId = 3, UserId = 4, Rating = 5, Comment = "Быстрая доставка", CreatedAt = DateTime.Today.AddDays(-2) });
            Reviews.Add(new Review { Id = 4, OrderId = 4, UserId = 5, Rating = 5, Comment = "Всё понравилось", CreatedAt = DateTime.Today.AddDays(-1) });
            Reviews.Add(new Review { Id = 5, OrderId = 5, UserId = 2, Rating = 4, Comment = "Хороший сервис", CreatedAt = DateTime.Today });
        }

        static void AddProduct(int categoryId, string name, string description, decimal price, int weight)
        {
            Products.Add(new Product { Id = Products.Count + 1, CategoryId = categoryId, Category = Categories.First(c => c.Id == categoryId).Name, Name = name, Description = description, Price = price, Weight = weight, Available = true });
        }

        static void AddOrder(int id, int userId, string address, decimal total, string comment, int statusId, int zoneId, int productId, int quantity)
        {
            Orders.Add(new CustomerOrder { Id = id, UserId = userId, ZoneId = zoneId, StatusId = statusId, DeliveryAddress = address, CreatedAt = DateTime.Today.AddDays(-6 + id), TotalAmount = total, Comment = comment });
            OrderItems.Add(new OrderItem { Id = OrderItems.Count + 1, OrderId = id, ProductId = productId, Quantity = quantity, PriceAtOrder = Products.First(p => p.Id == productId).Price });
        }
    }
}
