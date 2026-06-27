using Microsoft.Data.SqlClient;

namespace QualityTestbed.Data;

/// <summary>
/// Deliberately vulnerable data access — SQL injection + hardcoded connection
/// string with a password.
/// </summary>
public class UserRepository
{
    // Hardcoded connection string with embedded password (S2068 / S6437)
    private const string ConnectionString =
        "Server=prod-sql-01;Database=AppDb;User Id=sa;Password=Sup3rS3cret!;TrustServerCertificate=true";

    // SQL injection: untrusted input concatenated straight into the query (S2077 / S3649)
    public string? FindUserEmail(string userName)
    {
        using var connection = new SqlConnection(ConnectionString);
        var query = "SELECT Email FROM Users WHERE Name = '" + userName + "'";
        using var command = new SqlCommand(query, connection);

        connection.Open();
        var result = command.ExecuteScalar();
        return result?.ToString();
    }

    // More concatenation, this time across two tainted parameters
    public int CountOrders(string customerName, string status)
    {
        using var connection = new SqlConnection(ConnectionString);
        var sql = "SELECT COUNT(*) FROM Orders o JOIN Customers c ON o.CustomerId = c.Id " +
                  "WHERE c.Name = '" + customerName + "' AND o.Status = '" + status + "'";
        using var command = new SqlCommand(sql, connection);

        connection.Open();
        return (int)command.ExecuteScalar();
    }
}
