using ApiPc.DTOs;
using ApiPc.Models;

namespace ApiPc.Repositories.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с категориями
/// </summary>
public interface IProductCategoryRepository
{
    Task<List<ProductCategory>> GetAllAsync();
    Task<ProductCategory?> GetByIdAsync(int id);
    Task CreateAsync(CreateProductCategory category);
    Task UpdateAsync(UpdateProductCategory category);
    Task DeleteAsync(int id);
}