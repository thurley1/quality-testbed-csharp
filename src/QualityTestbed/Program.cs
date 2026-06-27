using QualityTestbed.Models;
using QualityTestbed.Orders;
using QualityTestbed.Pricing;
using QualityTestbed.Reporting;
using QualityTestbed.Security;

var customer = new Customer { Id = 1, Name = "Acme Co", IsPreferred = true, Country = "US" };
var order = new Order
{
    Id = 1001,
    Customer = customer,
    CouponCode = "SAVE10",
    Lines =
    {
        new OrderLine { Product = new Product { Name = "Widget", UnitPrice = 9.99m, Category = "electronics" }, Quantity = 120 },
        new OrderLine { Product = new Product { Name = "Apple", UnitPrice = 0.50m, Category = "grocery" }, Quantity = 30 }
    }
};

var total = new OrderProcessor().ProcessOrder(order);
var discount = new DiscountCalculator().Calculate(order);
var promo = new PromotionCalculator().Calculate(order);

Console.WriteLine($"Total: {total:C}  Discount: {discount:C}  Promo: {promo:C}");
Console.WriteLine("Token: " + CredentialManager.GenerateSessionToken());
Console.WriteLine("Hash:  " + CredentialManager.HashPassword("hunter2"));

var report = new ReportGenerator().BuildReport(
    "Monthly Report", customer, new List<Order> { order }, true, true, "USD", 50, "-- end --");
Console.WriteLine(report);
