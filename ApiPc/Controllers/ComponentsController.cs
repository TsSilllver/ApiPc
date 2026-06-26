using ApiPc.DTOs;
using ApiPc.Exceptions;
using ApiPc.Models;
using ApiPc.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiPc.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ComponentsController(IComponentRepository componentRepository) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Component>>> GetAllAsync()
    {
        var components = await componentRepository.GetAllAsync();
        return Ok(components);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Component>> GetByIdAsync(int id)
    {
        var component = await componentRepository.GetByIdAsync(id);

        if (component == null)
        {
            return NotFound();
        }

        return Ok(component);
    }

    [HttpPost]
    public async Task<ActionResult> CreateAsync([FromBody] CreateComponent createComponent)
    {
        // Валидация Name
        if (string.IsNullOrEmpty(createComponent.Name) || createComponent.Name.Length > 100)
        {
            return BadRequest("Название обязательно и не должно превышать 100 символов");
        }

        // Валидация Description
        if (string.IsNullOrEmpty(createComponent.Description) || createComponent.Description.Length > 2000)
        {
            return BadRequest("Описание обязательно и не должно превышать 2000 символов");
        }

        // Валидация Price
        if (createComponent.Price <= 0)
        {
            return BadRequest("Цена должна быть больше 0");
        }

        // Валидация Category
        if (string.IsNullOrEmpty(createComponent.Category) || createComponent.Category.Length > 100)
        {
            return BadRequest("Категория обязательна и не должна превышать 100 символов");
        }

        // Валидация Brand
        if (string.IsNullOrEmpty(createComponent.Brand) || createComponent.Brand.Length > 100)
        {
            return BadRequest("Бренд обязателен и не должен превышать 100 символов");
        }

        await componentRepository.CreateAsync(createComponent);

        return Created();
    }

    [HttpPut]
    public async Task<ActionResult> UpdateAsync([FromBody] UpdateComponent updateComponent)
    {
        // Валидация Id
        if (updateComponent.Id <= 0)
        {
            return BadRequest("Id должен быть больше 0");
        }

        // Валидация Name
        if (string.IsNullOrEmpty(updateComponent.Name) || updateComponent.Name.Length > 100)
        {
            return BadRequest("Название обязательно и не должно превышать 100 символов");
        }

        // Валидация Description
        if (string.IsNullOrEmpty(updateComponent.Description) || updateComponent.Description.Length > 2000)
        {
            return BadRequest("Описание обязательно и не должно превышать 2000 символов");
        }

        // Валидация Price
        if (updateComponent.Price <= 0)
        {
            return BadRequest("Цена должна быть больше 0");
        }

        // Валидация Category
        if (string.IsNullOrEmpty(updateComponent.Category) || updateComponent.Category.Length > 100)
        {
            return BadRequest("Категория обязательна и не должна превышать 100 символов");
        }

        // Валидация Brand
        if (string.IsNullOrEmpty(updateComponent.Brand) || updateComponent.Brand.Length > 100)
        {
            return BadRequest("Бренд обязателен и не должен превышать 100 символов");
        }

        try
        {
            await componentRepository.UpdateAsync(updateComponent);
        }
        catch (Exception)
        {
            return NotFound($"Компонент с id: {updateComponent.Id} не найден");
        }

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAsync(int id)
    {
        try
        {
            await componentRepository.DeleteAsync(id);
        }
        catch (NotFoundException)
        {
            return NotFound($"Компонент с id: {id} не найден");
        }
        catch (Exception)
        {
            return BadRequest("Произошла ошибка при удалении");
        }

        return Ok();
    }
}