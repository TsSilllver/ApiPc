using ApiPc.DTOs;
using ApiPc.Exceptions;
using ApiPc.Models;
using ApiPc.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiPc.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductCategoriesController(IProductCategoryRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProductCategory>>> GetAllAsync()
    {
        var categories = await repository.GetAllAsync();
        return Ok(categories);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductCategory>> GetByIdAsync(int id)
    {
        var category = await repository.GetByIdAsync(id);

        if (category == null)
            return NotFound($"Категория с id: {id} не найдена");

        return Ok(category);
    }

    [HttpPost]
    public async Task<ActionResult> CreateAsync([FromBody] CreateProductCategory category)
    {
        // Валидация
        if (string.IsNullOrWhiteSpace(category.Name))
            return BadRequest("Название категории обязательно");

        if (category.Name.Length > 100)
            return BadRequest("Название категории не должно превышать 100 символов");

        await repository.CreateAsync(category);
        return Created();
    }

    [HttpPut]
    public async Task<ActionResult> UpdateAsync([FromBody] UpdateProductCategory category)
    {
        // Валидация
        if (category.Id <= 0)
            return BadRequest("Id категории должен быть больше 0");

        if (string.IsNullOrWhiteSpace(category.Name))
            return BadRequest("Название категории обязательно");

        if (category.Name.Length > 100)
            return BadRequest("Название категории не должно превышать 100 символов");

        try
        {
            await repository.UpdateAsync(category);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAsync(int id)
    {
        try
        {
            await repository.DeleteAsync(id);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }

        return Ok();
    }
}