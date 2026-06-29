using ApiPc.DTOs;
using ApiPc.Exceptions;
using ApiPc.Models;
using ApiPc.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiPc.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetAllAsync()
    {
        var products = await repository.GetAllAsync();
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetByIdAsync(int id)
    {
        var product = await repository.GetByIdAsync(id);

        if (product == null)
            return NotFound($"Товар с id: {id} не найден");

        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult> CreateAsync([FromBody] CreateProduct product)
    {
        // Валидация
        if (string.IsNullOrWhiteSpace(product.Name))
            return BadRequest("Название товара обязательно");

        if (product.Name.Length > 100)
            return BadRequest("Название товара не должно превышать 100 символов");

        if (string.IsNullOrWhiteSpace(product.Description))
            return BadRequest("Описание товара обязательно");

        if (product.Description.Length > 2000)
            return BadRequest("Описание товара не должно превышать 2000 символов");

        if (product.Price <= 0)
            return BadRequest("Цена должна быть больше 0");

        if (product.CategoryId <= 0)
            return BadRequest("Id категории должен быть больше 0");

        try
        {
            await repository.CreateAsync(product);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }

        return Created();
    }

    [HttpPut]
    public async Task<ActionResult> UpdateAsync([FromBody] UpdateProduct product)
    {
        // Валидация
        if (product.Id <= 0)
            return BadRequest("Id товара должен быть больше 0");

        if (string.IsNullOrWhiteSpace(product.Name))
            return BadRequest("Название товара обязательно");

        if (product.Name.Length > 100)
            return BadRequest("Название товара не должно превышать 100 символов");

        if (string.IsNullOrWhiteSpace(product.Description))
            return BadRequest("Описание товара обязательно");

        if (product.Description.Length > 2000)
            return BadRequest("Описание товара не должно превышать 2000 символов");

        if (product.Price <= 0)
            return BadRequest("Цена должна быть больше 0");

        if (product.CategoryId <= 0)
            return BadRequest("Id категории должен быть больше 0");

        try
        {
            await repository.UpdateAsync(product);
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