namespace ApiPc.DTOs;

/// <summary>
/// DTO для создания категории товара
/// </summary>
public class CreateProductCategory
{
    public required string Name { get; set; }
    public string? Description { get; set; }
}