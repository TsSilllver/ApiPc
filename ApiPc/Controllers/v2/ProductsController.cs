using ApiPc.DTOs;
using ApiPc.Models;
using ApiPc.Repositories.Interfaces;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace ApiPc.Controllers.v2;

[ApiController]
[Route("api/v{version:apiVersion}/products")]
[ApiVersion("2.0")]
public class ProductsController : ControllerBase
{
    private readonly IProductRepository _repository;

    public ProductsController(IProductRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<List<Product>>> GetAllAsync()
    {
        var products = await _repository.GetAllAsync();
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product == null)
            return NotFound($"Товар с id: {id} не найден");
        return Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult> CreateAsync([FromBody] CreateProduct product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
            return BadRequest("Название товара обязательно");

        try
        {
            await _repository.CreateAsync(product);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }

        return Created();
    }

    [HttpPut]
    public async Task<ActionResult> UpdateAsync([FromBody] UpdateProduct product)
    {
        try
        {
            await _repository.UpdateAsync(product);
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