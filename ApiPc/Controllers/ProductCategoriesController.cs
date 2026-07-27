using ApiPc.DTOs;
using ApiPc.Models;
using ApiPc.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiPc.Controllers;

[ApiController]
[Route("api/productcategories")]
public class ProductCategoriesController : ControllerBase
{
    private readonly IProductCategoryRepository _repository;

    public ProductCategoriesController(IProductCategoryRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductCategory>>> GetAllAsync()
    {
        var categories = await _repository.GetAllAsync();
        return Ok(categories);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductCategory>> GetByIdAsync(int id)
    {
        var category = await _repository.GetByIdAsync(id);
        if (category == null)
            return NotFound($"Категория с id: {id} не найдена");
        return Ok(category);
    }

    [HttpPost]
    public async Task<ActionResult> CreateAsync([FromBody] CreateProductCategory category)
    {
        if (string.IsNullOrWhiteSpace(category.Name))
            return BadRequest("Название категории обязательно");

        await _repository.CreateAsync(category);
        return Created();
    }

    [HttpPut]
    public async Task<ActionResult> UpdateAsync([FromBody] UpdateProductCategory category)
    {
        try
        {
            await _repository.UpdateAsync(category);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAsync(int id)
    {
        try
        {
            await _repository.DeleteAsync(id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }

        return Ok();
    }
}