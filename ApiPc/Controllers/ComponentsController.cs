using ApiPc.Data;
using ApiPc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiPc.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ComponentsController(ComponentsContext componentsContext) : ControllerBase
{
    // GET: api/components
    [HttpGet]
    public async Task<List<Component>> GetAsync()
    {
        return await componentsContext.Components.ToListAsync();
    }

    // GET: api/components/{id}
    [HttpGet("{id}")]
    public async Task<Component> GetByIdAsync(int id)
    {
        return await componentsContext.Components.FirstAsync(x => x.Id == id);
    }

    // POST: api/components
    [HttpPost]
    public async Task CreateAsync([FromBody] Component component)
    {
        await componentsContext.AddAsync(component);
        await componentsContext.SaveChangesAsync();
    }

    // PUT: api/components
    [HttpPut]
    public async Task UpdateAsync([FromBody] Component component)
    {
        var updatingComponent = await componentsContext.Components.FirstAsync(x => x.Id == component.Id);

        updatingComponent.Name = component.Name;
        updatingComponent.Description = component.Description;
        updatingComponent.Price = component.Price;
        updatingComponent.Category = component.Category;
        updatingComponent.Brand = component.Brand;

        await componentsContext.SaveChangesAsync();
    }

    // DELETE: api/components/{id}
    [HttpDelete("{id}")]
    public async Task DeleteAsync(int id)
    {
        var component = await componentsContext.Components.FirstAsync(x => x.Id == id);
        componentsContext.Remove(component);
        await componentsContext.SaveChangesAsync();
    }
}
