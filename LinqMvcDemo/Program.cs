using LinqMvcDemo.Data;
using LinqMvcDemo.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// DbContext con SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Migrar y sembrar datos al iniciar (para la demo)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (!db.Products.Any())
    {
        db.Products.AddRange(new[]
        {
            new Product { Name = "Manzana",  Price = 1.20m, Stock = 10, Category="Fruta" },
            new Product { Name = "Banana",   Price = 0.80m, Stock = 0,  Category="Fruta" },
            new Product { Name = "Fresa",    Price = 2.50m, Stock = 5,  Category="Fruta" },
            new Product { Name = "Lechuga",  Price = 1.00m, Stock = 8,  Category="Vegetal" },
            new Product { Name = "Tomate",   Price = 1.10m, Stock = 3,  Category="Vegetal" },
            new Product { Name = "Pan",      Price = 1.30m, Stock = 12, Category="Panadería" },
            new Product { Name = "Harina",   Price = 2.00m, Stock = 6,  Category="Abarrotes" },
            new Product { Name = "Azúcar",   Price = 1.90m, Stock = 0,  Category="Abarrotes" }
        });
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Rutas MVC por defecto → /Products
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Products}/{action=Index}/{id?}");

app.Run();