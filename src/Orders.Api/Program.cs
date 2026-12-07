using System.IO.Compression;
using Amazon.SecretsManager;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Orders.Api.Configuration;
using Orders.Api.Data;
using Orders.Api.Repositories;
using Orders.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// The database credential comes from AWS Secrets Manager (Database:SecretName); the secret's
// JSON holds "username" and "password". Region and credentials are found by the AWS SDK chain.
var baseConnectionString = builder.Configuration.GetConnectionString("OrdersDb")
    ?? throw new InvalidOperationException("ConnectionStrings:OrdersDb is missing.");
var secretsManager = builder.Configuration.GetAWSOptions().CreateServiceClient<IAmazonSecretsManager>();
((IConfigurationBuilder)builder.Configuration).Add(new SecretsManagerConfigurationSource(
    secretsManager, builder.Configuration["Database:SecretName"], baseConnectionString));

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
{
    options.Level = CompressionLevel.Fastest;
});
builder.Services.Configure<GzipCompressionProviderOptions>(options =>
{
    options.Level = CompressionLevel.SmallestSize;
});

builder.Services.AddControllers();
builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrdersDb")));
builder.Services.AddScoped<ISqlOrderRepository, SqlOrderRepository>();
builder.Services.AddScoped<IEfOrderRepository, EfOrderRepository>();
builder.Services.AddScoped<OrderService>();

var app = builder.Build();
app.UseResponseCompression();
app.MapControllers();
app.Run();
