namespace ApiPc.DTOs;

/// <summary>
/// DTO для обновления категории товара
/// </summary>
public class UpdateProductCategory
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
}