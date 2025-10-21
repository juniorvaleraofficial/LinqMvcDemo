using LinqMvcDemo.Data;
using LinqMvcDemo.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LinqMvcDemo.Controllers;

public class ProductsController : Controller
{
    private readonly AppDbContext _db;
    public ProductsController(AppDbContext db) => _db = db;

    // GET /Products?search=&sort=price|name&onlyInStock=true&page=1&pageSize=5&category=Fruta
    public async Task<IActionResult> Index(
        string? search,
        string? sort,
        bool? onlyInStock,
        int page = 1,
        int pageSize = 5,
        string? category = null)
    {
        // 1) Receta (no se ejecuta aún): IQueryable = ejecución diferida
        IQueryable<Product> q = _db.Products.AsNoTracking();

        // FILTRO: texto
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(p => p.Name.Contains(search));

        // FILTRO: por categoría
        if (!string.IsNullOrWhiteSpace(category))
            q = q.Where(p => p.Category == category);

        // FILTRO: solo disponibles
        if (onlyInStock == true)
            q = q.Where(p => p.Stock > 0);

        // ORDEN
        q = sort switch
        {
            "price" => q.OrderBy(p => p.Price),
            "name" => q.OrderBy(p => p.Name),
            _ => q.OrderBy(p => p.Id)
        };

        // PAGINACIÓN (siempre después de ordenar)
        int total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize)
                           .Take(pageSize)
                           .Select(p => new ProductCard( // PROYECCIÓN (emplatado)
                               p.Id, p.Name, $"USD {p.Price:F2}", p.Stock, p.Category))
                           .ToListAsync(); // aquí recién “se sirve el plato”

        var vm = new ProductsIndexVm(
            Items: items,
            Total: total,
            Page: page,
            PageSize: pageSize,
            Search: search,
            Sort: sort,
            OnlyInStock: onlyInStock ?? false,
            Category: category
        );

        return View(vm);
    }
}

// ViewModels (platos para la vista)
public record ProductCard(int Id, string Name, string PriceLabel, int Stock, string Category);

public record ProductsIndexVm(
    List<ProductCard> Items,
    int Total,
    int Page,
    int PageSize,
    string? Search,
    string? Sort,
    bool OnlyInStock,
    string? Category);

