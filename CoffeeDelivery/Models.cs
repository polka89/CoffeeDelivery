namespace CoffeeDelivery
{
    public class User { public int Id { get; set; } public string Login { get; set; } public string FullName { get; set; } public int RoleId { get; set; } }
    public class Product { public int Id { get; set; } public int CategoryId { get; set; } public string Category { get; set; } public string Name { get; set; } public string Description { get; set; } public decimal Price { get; set; } public int Weight { get; set; } public int Quantity { get; set; } public bool Available { get; set; } public override string ToString() { return Name + " — " + Price + " ₽, " + Weight + " г"; } }
}
