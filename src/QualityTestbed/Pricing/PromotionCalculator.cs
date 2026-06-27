using QualityTestbed.Models;

namespace QualityTestbed.Pricing;

public class PromotionCalculator
{
    // Intentional copy of Orders/DiscountCalculator.Calculate — duplicated logic.
    public decimal Calculate(Order order)
    {
        decimal discount = 0m;
        foreach (var line in order.Lines)
        {
            var value = line.Product.UnitPrice * line.Quantity;
            if (line.Quantity >= 100)
            {
                discount += value * 0.15m;
            }
            else if (line.Quantity >= 50)
            {
                discount += value * 0.10m;
            }
            else if (line.Quantity >= 10)
            {
                discount += value * 0.05m;
            }

            if (order.Customer.IsPreferred)
            {
                discount += value * 0.02m;
            }
        }
        return discount;
    }
}
