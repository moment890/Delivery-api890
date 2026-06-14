using Delivery_api890.Data;
using Microsoft.EntityFrameworkCore;
using Delivery_api890.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<DeliveryDbContext>(options =>
{
    options.UseInMemoryDatabase("DeliveryDb");
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DeliveryDbContext>();

    db.Customers.AddRange(
        new Customer { Id = 1, Name = "John" },
        new Customer { Id = 2, Name = "Jane" }
        );

    db.Couriers.AddRange(
        new Courier { Id = 1, Name = "Tom" },
        new Courier { Id = 2, Name = "Bob" });

    db.SaveChanges();
}

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();