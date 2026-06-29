namespace ApiPc.DTOs;

/// <summary>
/// DTO для создания товара
/// </summary>
public class CreateProduct
{
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required decimal Price { get; set; }
    public required int CategoryId { get; set; }
}