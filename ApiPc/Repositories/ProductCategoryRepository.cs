using ApiPc.Data;
using ApiPc.DTOs;
using ApiPc.Exceptions;
using ApiPc.Models;
using ApiPc.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiPc.Repositories;

/// <summary>
/// Репозиторий для работы с категориями
/// </summary>
public class ProductCategoryRepository(AppDbContext context) : IProductCategoryRepository
{
    public async Task<List<ProductCategory>> GetAllAsync()
    {
        return await context.ProductCategories.ToListAsync();
    }

    public async Task<ProductCategory?> GetByIdAsync(int id)
    {
        return await context.ProductCategories.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task CreateAsync(CreateProductCategory category)
    {
        var newCategory = new ProductCategory
        {
            Name = category.Name,
            Description = category.Description
        };

        await context.ProductCategories.AddAsync(newCategory);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(UpdateProductCategory category)
    {
        var existingCategory = await context.ProductCategories.FirstOrDefaultAsync(x => x.Id == category.Id)
            ?? throw new NotFoundException($"Категория с id: {category.Id} не найдена");

        existingCategory.Name = category.Name;
        existingCategory.Description = category.Description;

        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var category = await context.ProductCategories.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new NotFoundException($"Категория с id: {id} не найдена");

        context.ProductCategories.Remove(category);
        await context.SaveChangesAsync();
    }
}