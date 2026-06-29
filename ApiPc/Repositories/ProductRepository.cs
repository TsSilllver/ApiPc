using ApiPc.Data;
using ApiPc.DTOs;
using ApiPc.Exceptions;
using ApiPc.Models;
using ApiPc.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiPc.Repositories;

/// <summary>
/// Репозиторий для работы с товарами
/// </summary>
public class ProductRepository(AppDbContext context) : IProductRepository
{
    public async Task<List<Product>> GetAllAsync()
    {
        return await context.Products
            .Include(x => x.Category)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await context.Products
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task CreateAsync(CreateProduct product)
    {
        var category = await context.ProductCategories.FirstOrDefaultAsync(x => x.Id == product.CategoryId)
            ?? throw new NotFoundException($"Категория с id: {product.CategoryId} не найдена");

        var newProduct = new Product
        {
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId
        };

        await context.Products.AddAsync(newProduct);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(UpdateProduct product)
    {
        var existingProduct = await context.Products.FirstOrDefaultAsync(x => x.Id == product.Id)
            ?? throw new NotFoundException($"Товар с id: {product.Id} не найден");

        var category = await context.ProductCategories.FirstOrDefaultAsync(x => x.Id == product.CategoryId)
            ?? throw new NotFoundException($"Категория с id: {product.CategoryId} не найдена");

        existingProduct.Name = product.Name;
        existingProduct.Description = product.Description;
        existingProduct.Price = product.Price;
        existingProduct.CategoryId = product.CategoryId;

        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await context.Products.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new NotFoundException($"Товар с id: {id} не найден");

        context.Products.Remove(product);
        await context.SaveChangesAsync();
    }
}