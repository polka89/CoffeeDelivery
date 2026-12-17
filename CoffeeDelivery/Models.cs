namespace CoffeeDelivery
{
    public class Role { public int Id { get; set; } public string Name { get; set; } public override string ToString() { return Name; } }
    public class User { public int Id { get; set; } public string Login { get; set; } public string Password { get; set; } public string FullName { get; set; } public string Phone { get; set; } public int RoleId { get; set; } }
    public class Category { public int Id { get; set; } public string Name { get; set; } }
    public class Product { public int Id { get; set; } public int CategoryId { get; set; } public string Category { get; set; } public string Name { get; set; } public string Description { get; set; } public decimal Price { get; set; } public int Weight { get; set; } public int Quantity { get; set; } public bool Available { get; set; } }
    public class Courier { public int Id { get; set; } public string FullName { get; set; } public string Phone { get; set; } public string TransportType { get; set; } public bool IsActive { get; set; } public override string ToString() { return Id + " | " + FullName + " | " + Phone; } }
    public class DeliveryZone { public int Id { get; set; } public string DistrictName { get; set; } public decimal DeliveryCost { get; set; } public decimal MinOrderAmount { get; set; } public override string ToString() { return Id + "|" + DistrictName + " — доставка " + DeliveryCost + " ₽, от " + MinOrderAmount + " ₽"; } }
    public class OrderStatus { public int Id { get; set; } public string Name { get; set; } public override string ToString() { return Name; } }
    public class CustomerOrder { public int Id { get; set; } public int UserId { get; set; } public int? CourierId { get; set; } public int ZoneId { get; set; } public int StatusId { get; set; } public string DeliveryAddress { get; set; } public System.DateTime CreatedAt { get; set; } public decimal TotalAmount { get; set; } public string Comment { get; set; } }
    public class OrderItem { public int Id { get; set; } public int OrderId { get; set; } public int ProductId { get; set; } public int Quantity { get; set; } public decimal PriceAtOrder { get; set; } }
    public class Review { public int Id { get; set; } public int OrderId { get; set; } public int UserId { get; set; } public int Rating { get; set; } public string Comment { get; set; } public System.DateTime CreatedAt { get; set; } }
    public class CartLine { public Product Product { get; set; } public int Quantity { get; set; } public string Name { get { return Product.Name; } } public decimal Price { get { return Product.Price; } } public int Weight { get { return Product.Weight; } } }
    public class OrderSummary { public string Date { get; set; } public string Products { get; set; } public string Address { get; set; } public string Amount { get; set; } public string Status { get; set; } }
}
