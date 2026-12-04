using Amazon.SecretsManager;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.EntityFrameworkCore;
using Orders.Api.Data;
using Orders.Api.Repositories;
using Orders.Api.Services;
using System.IO.Compression;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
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
builder.Services.Configure<BrotliCompressionProviderOptions>(options => options.Level = CompressionLevel.Fastest);
builder.Services.Configure<GzipCompressionProviderOptions>(options => options.Level = CompressionLevel.SmallestSize);

// The database credentials come from AWS Secrets Manager (Database:SecretName), read once at startup.
// Region and credentials come from AWS:Region and the SDK's default chain (instance/task/IRSA role).
string ordersConnectionString;
using (var secretsManager = builder.Configuration.GetAWSOptions().CreateServiceClient<IAmazonSecretsManager>())
{
    ordersConnectionString = await OrdersConnectionStringFactory.CreateAsync(builder.Configuration, secretsManager);
}

builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseSqlServer(ordersConnectionString));
builder.Services.AddScoped<ISqlOrderRepository, SqlOrderRepository>();
builder.Services.AddScoped<IEfOrderRepository, EfOrderRepository>();
builder.Services.AddScoped<OrderService>();

var app = builder.Build();
app.UseResponseCompression();
app.MapControllers();
app.Run();
