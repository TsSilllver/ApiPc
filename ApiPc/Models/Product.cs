namespace ApiPc.Models;

/// <summary>
/// Товар
/// </summary>
public class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required decimal Price { get; set; }
    public required int CategoryId { get; set; }

    public ProductCategory? Category { get; set; }
}