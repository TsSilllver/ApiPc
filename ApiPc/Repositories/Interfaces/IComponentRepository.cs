using ApiPc.DTOs;
using ApiPc.Models;

namespace ApiPc.Repositories.Interfaces;

public interface IComponentRepository
{
    Task<List<Component>> GetAllAsync();
    Task<Component?> GetByIdAsync(int id);
    Task CreateAsync(CreateComponent component);
    Task UpdateAsync(UpdateComponent component);
    Task DeleteAsync(int id);
}