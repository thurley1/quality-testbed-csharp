namespace QualityTestbed.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public bool IsPreferred { get; set; }
    public string Country { get; set; } = "US";
}

public class Product
{
    public int Id { get; set; }
    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public string Category { get; set; } = "general";
}

public class OrderLine
{
    public Product Product { get; set; } = new();
    public int Quantity { get; set; }
}

public class Order
{
    public int Id { get; set; }
    public Customer Customer { get; set; } = new();
    public List<OrderLine> Lines { get; set; } = new();
    public string Status { get; set; } = "new";
    public string CouponCode { get; set; } = "";
}
