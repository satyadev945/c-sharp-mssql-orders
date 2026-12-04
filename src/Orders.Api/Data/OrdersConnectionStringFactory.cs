using System.Text.Json;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using Microsoft.Data.SqlClient;

namespace Orders.Api.Data;

/// <summary>
/// Builds the OrdersDb connection string at startup. The user name and password come from the
/// AWS Secrets Manager secret named by Database:SecretName (JSON with "username" and "password");
/// the host (for example the RDS Proxy endpoint) and the pool settings stay in ConnectionStrings:OrdersDb.
/// </summary>
public static class OrdersConnectionStringFactory
{
    public static async Task<string> CreateAsync(IConfiguration configuration, IAmazonSecretsManager secretsManager)
    {
        var baseString = configuration.GetConnectionString("OrdersDb")
            ?? throw new InvalidOperationException("ConnectionStrings:OrdersDb is missing.");
        var builder = new SqlConnectionStringBuilder(baseString);

        var secretName = configuration["Database:SecretName"];
        if (!string.IsNullOrWhiteSpace(secretName))
        {
            var response = await secretsManager.GetSecretValueAsync(new GetSecretValueRequest { SecretId = secretName });
            using var json = JsonDocument.Parse(response.SecretString);
            if (!json.RootElement.TryGetProperty("username", out var user)
                || !json.RootElement.TryGetProperty("password", out var password))
            {
                throw new InvalidOperationException("The database secret must hold 'username' and 'password'.");
            }

            builder.UserID = user.GetString() ?? "";
            builder.Password = password.GetString() ?? "";
        }

        return builder.ConnectionString;
    }
}
