using LinqMvcDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace LinqMvcDemo.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }
    public DbSet<Product> Products => Set<Product>();
}