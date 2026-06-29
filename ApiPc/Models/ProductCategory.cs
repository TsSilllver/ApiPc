namespace ApiPc.Models;

/// <summary>
/// Категория товара
/// </summary>
public class ProductCategory
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }

    // Навигационное свойство для связи с товарами
    public ICollection<Product>? Products { get; set; }
}