using System.Text.Json;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using Microsoft.Data.SqlClient;

namespace Orders.Api.Configuration;

/// <summary>
/// Supplies ConnectionStrings:OrdersDb with the credentials held in AWS Secrets Manager.
/// The secret (Database:SecretName) is a JSON object with "username" and "password".
/// No password is read from any settings file or plain environment variable.
/// </summary>
public sealed class SecretsManagerConfigurationSource : IConfigurationSource
{
    private readonly IAmazonSecretsManager _secretsManager;
    private readonly string? _secretName;
    private readonly string _baseConnectionString;

    public SecretsManagerConfigurationSource(
        IAmazonSecretsManager secretsManager, string? secretName, string baseConnectionString)
    {
        _secretsManager = secretsManager;
        _secretName = secretName;
        _baseConnectionString = baseConnectionString;
    }

    public IConfigurationProvider Build(IConfigurationBuilder builder)
        => new SecretsManagerConfigurationProvider(_secretsManager, _secretName, _baseConnectionString);
}

public sealed class SecretsManagerConfigurationProvider : ConfigurationProvider
{
    private const string ConnectionStringKey = "ConnectionStrings:OrdersDb";

    private readonly IAmazonSecretsManager _secretsManager;
    private readonly string? _secretName;
    private readonly string _baseConnectionString;

    public SecretsManagerConfigurationProvider(
        IAmazonSecretsManager secretsManager, string? secretName, string baseConnectionString)
    {
        _secretsManager = secretsManager;
        _secretName = secretName;
        _baseConnectionString = baseConnectionString;
    }

    public override void Load()
    {
        var builder = new SqlConnectionStringBuilder(_baseConnectionString);
        // The credential never comes from a settings file: it is replaced by the secret's value.
        builder.Remove("Password");

        if (!string.IsNullOrWhiteSpace(_secretName))
        {
            var response = _secretsManager
                .GetSecretValueAsync(new GetSecretValueRequest { SecretId = _secretName })
                .GetAwaiter().GetResult();

            using var document = JsonDocument.Parse(response.SecretString);
            var root = document.RootElement;
            if (root.TryGetProperty("username", out var username) && username.GetString() is { Length: > 0 } user)
            {
                builder.UserID = user;
            }

            if (root.TryGetProperty("password", out var password) && password.GetString() is { } pwd)
            {
                builder.Password = pwd;
            }
        }

        Data[ConnectionStringKey] = builder.ConnectionString;
    }
}
