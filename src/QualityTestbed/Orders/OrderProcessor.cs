using QualityTestbed.Models;

namespace QualityTestbed.Orders;

/// <summary>
/// One big high-complexity method with magic numbers, deep nesting, and a
/// swallowed exception — classic maintainability smells.
/// </summary>
public class OrderProcessor
{
    // High cyclomatic / cognitive complexity (S3776), magic numbers (S109),
    // empty catch (S2486 / S108), deeply nested conditionals.
    public decimal ProcessOrder(Order order)
    {
        decimal total = 0m;

        if (order == null)
        {
            return 0m;
        }

        foreach (var line in order.Lines)
        {
            var lineTotal = line.Product.UnitPrice * line.Quantity;

            if (line.Quantity > 100)
            {
                lineTotal = lineTotal * 0.85m;
            }
            else if (line.Quantity > 50)
            {
                lineTotal = lineTotal * 0.90m;
            }
            else if (line.Quantity > 20)
            {
                lineTotal = lineTotal * 0.95m;
            }

            if (line.Product.Category == "electronics")
            {
                if (order.Customer.IsPreferred)
                {
                    if (order.Customer.Country == "US")
                    {
                        lineTotal = lineTotal - (lineTotal * 0.03m);
                    }
                    else if (order.Customer.Country == "CA")
                    {
                        lineTotal = lineTotal - (lineTotal * 0.02m);
                    }
                    else
                    {
                        lineTotal = lineTotal - (lineTotal * 0.01m);
                    }
                }
            }
            else if (line.Product.Category == "grocery")
            {
                if (line.Quantity > 10)
                {
                    lineTotal = lineTotal * 0.98m;
                }
            }

            total += lineTotal;
        }

        if (order.CouponCode == "SAVE10")
        {
            total = total * 0.90m;
        }
        else if (order.CouponCode == "SAVE20")
        {
            total = total * 0.80m;
        }
        else if (order.CouponCode == "HALF")
        {
            total = total * 0.50m;
        }

        if (total > 1000m)
        {
            total = total - 25m;
        }

        try
        {
            AuditTotal(order.Id, total);
        }
        catch (Exception)
        {
            // swallowed on purpose
        }

        return total;
    }

    private void AuditTotal(int orderId, decimal total)
    {
        if (total < 0)
        {
            throw new InvalidOperationException("negative total");
        }
    }
}
