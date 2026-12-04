using System.IO.Compression;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Orders.Api.Data;
using Orders.Api.Repositories;
using Orders.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// cr-dotnet-0009: Retrieve database password from Azure Key Vault and inject into connection string
var connectionString = builder.Configuration.GetConnectionString("OrdersDb");
var keyVaultUrl = builder.Configuration["KeyVault:Url"];
var passwordSecretName = builder.Configuration["Database:PasswordSecret"];

if (!string.IsNullOrEmpty(keyVaultUrl) && !string.IsNullOrEmpty(passwordSecretName))
{
    var secretClient = new SecretClient(new Uri(keyVaultUrl), new DefaultAzureCredential());
    var secretResponse = await secretClient.GetSecretAsync(passwordSecretName);
    var password = secretResponse.Value.Value;

    var sqlBuilder = new SqlConnectionStringBuilder(connectionString)
    {
        Password = password
    };
    connectionString = sqlBuilder.ConnectionString;
}

builder.Services.AddControllers();
// cr-dotnet-0013: EF Core with connection resiliency for Azure SQL
builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseSqlServer(connectionString, sqlOptions =>
    {
        sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(30),
            errorNumbersToAdd: null);
        sqlOptions.CommandTimeout(60);
    }));
builder.Services.AddScoped<ISqlOrderRepository, SqlOrderRepository>();
builder.Services.AddScoped<IEfOrderRepository, EfOrderRepository>();
builder.Services.AddScoped<OrderService>();

// cr-dotnet-1016: Response compression for Azure App Service
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
    options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[]
    {
        "text/html",
        "text/css",
        "application/javascript",
        "application/json",
        "image/svg+xml"
    });
});

builder.Services.Configure<BrotliCompressionProviderOptions>(options =>
    options.Level = CompressionLevel.Fastest);

builder.Services.Configure<GzipCompressionProviderOptions>(options =>
    options.Level = CompressionLevel.Optimal);

var app = builder.Build();
app.UseResponseCompression();
app.UseRouting();
app.MapControllers();
app.Run();
