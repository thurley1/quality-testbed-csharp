using System.Text;
using QualityTestbed.Models;

namespace QualityTestbed.Reporting;

public class ReportGenerator
{
    // Too many parameters (S107) — should be a parameter object.
    public string BuildReport(
        string title,
        Customer customer,
        List<Order> orders,
        bool includeTotals,
        bool includeTax,
        string currency,
        int pageSize,
        string footer)
    {
        var sb = new StringBuilder();
        sb.AppendLine(title);
        sb.AppendLine("Customer: " + customer.Name);

        // Bug: result of an immutable-string method is ignored (S2201).
        title.ToUpperInvariant();

        foreach (var order in orders)
        {
            sb.AppendLine($"Order {order.Id} ({order.Status}) in {currency}");
        }

        if (includeTotals)
        {
            sb.AppendLine("Totals included");
        }

        // TODO: handle refunds and partial shipments here (S1135)
        sb.AppendLine(footer);
        return sb.ToString();
    }

    // Dead code: never called anywhere (S1144).
    private decimal ApplyLegacyTax(decimal amount)
    {
        return amount * 1.2m;
    }

    // Another unused private field (S1144).
    private readonly int _maxRows = 5000;
}
