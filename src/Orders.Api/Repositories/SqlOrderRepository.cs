using Microsoft.Data.SqlClient;
using Orders.Api.Entities;

namespace Orders.Api.Repositories;

public sealed class SqlOrderRepository : ISqlOrderRepository
{
    private readonly string _connectionString;

    public SqlOrderRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("OrdersDb")
            ?? throw new InvalidOperationException("ConnectionStrings:OrdersDb is missing.");
    }

    public async Task<List<Order>> FindRecentAsync(string status, int limit)
    {
        const string sql = """
            SELECT TOP (@limit) order_id, customer_id, status, total_amount, created_at
            FROM [dbo].[orders] WITH (NOLOCK)
            WHERE ISNULL(status, 'NEW') = @status
              AND created_at >= DATEADD(day, -30, GETDATE())
              AND LEN(status) > 0
            ORDER BY order_id DESC
            """;

        var orders = new List<Order>();
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add(new SqlParameter("@limit", limit));
        command.Parameters.Add(new SqlParameter("@status", status));
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            orders.Add(Read(reader));
        }

        return orders;
    }

    public async Task<int> InsertAsync(int customerId, string status, decimal totalAmount)
    {
        const string sql = """
            INSERT INTO [dbo].[orders] (customer_id, status, total_amount)
            OUTPUT INSERTED.order_id
            VALUES (@customerId, @status, @totalAmount)
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add(new SqlParameter("@customerId", customerId));
        command.Parameters.Add(new SqlParameter("@status", status));
        command.Parameters.Add(new SqlParameter("@totalAmount", totalAmount));
        var id = await command.ExecuteScalarAsync();
        return Convert.ToInt32(id);
    }

    public async Task TouchAsync(int orderId)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand("EXEC dbo.usp_touch_order @order_id = @orderId", connection);
        command.Parameters.Add(new SqlParameter("@orderId", orderId));
        await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> CanConnectAsync()
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(
            "SELECT CASE WHEN @@VERSION LIKE '%Microsoft%' THEN 1 ELSE 0 END",
            connection);
        var ok = await command.ExecuteScalarAsync();
        return Convert.ToInt32(ok) == 1;
    }

    private static Order Read(SqlDataReader reader)
    {
        return new Order
        {
            OrderId = reader.GetInt32(reader.GetOrdinal("order_id")),
            CustomerId = reader.GetInt32(reader.GetOrdinal("customer_id")),
            Status = reader.GetString(reader.GetOrdinal("status")),
            TotalAmount = reader.GetDecimal(reader.GetOrdinal("total_amount")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at"))
        };
    }
}
