using ApiPc.Data;
using ApiPc.DTOs;
using ApiPc.Exceptions;
using ApiPc.Models;
using ApiPc.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiPc.Repositories;

public class ComponentRepository(ComponentsContext context) : IComponentRepository
{
    public async Task<List<Component>> GetAllAsync()
    {
        return await context.Components.ToListAsync();
    }

    public async Task<Component?> GetByIdAsync(int id)
    {
        return await context.Components.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task CreateAsync(CreateComponent createComponent)
    {
        var component = new Component
        {
            Name = createComponent.Name,
            Description = createComponent.Description,
            Price = createComponent.Price,
            Category = createComponent.Category,
            Brand = createComponent.Brand
        };

        await context.Components.AddAsync(component);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(UpdateComponent updateComponent)
    {
        var updatingComponent = await context.Components.FirstAsync(x => x.Id == updateComponent.Id);

        updatingComponent.Name = updateComponent.Name;
        updatingComponent.Description = updateComponent.Description;
        updatingComponent.Price = updateComponent.Price;
        updatingComponent.Category = updateComponent.Category;
        updatingComponent.Brand = updateComponent.Brand;

        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var component = await context.Components.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new NotFoundException($"Компонент с id: {id} не найден");

        context.Components.Remove(component);
        await context.SaveChangesAsync();
    }
}