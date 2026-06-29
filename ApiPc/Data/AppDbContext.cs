using ApiPc.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiPc.Data;

/// <summary>
/// Контекст базы данных приложения
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ProductCategory> ProductCategories { get; set; }
    public DbSet<Product> Products { get; set; }
}