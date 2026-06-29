using ApiPc.DTOs;
using ApiPc.Models;

namespace ApiPc.Repositories.Interfaces;

/// <summary>
/// Интерфейс репозитория для работы с товарами
/// </summary>
public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task CreateAsync(CreateProduct product);
    Task UpdateAsync(UpdateProduct product);
    Task DeleteAsync(int id);
}