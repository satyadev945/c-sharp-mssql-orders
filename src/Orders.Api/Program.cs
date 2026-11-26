using Microsoft.EntityFrameworkCore;
using Orders.Api.Data;
using Orders.Api.Repositories;
using Orders.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("OrdersDb")));
builder.Services.AddScoped<ISqlOrderRepository, SqlOrderRepository>();
builder.Services.AddScoped<IEfOrderRepository, EfOrderRepository>();
builder.Services.AddScoped<OrderService>();

var app = builder.Build();
app.MapControllers();
app.Run();
