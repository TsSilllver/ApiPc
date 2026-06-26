namespace ApiPc.DTOs;

public class UpdateComponent
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required decimal Price { get; set; }
    public required string Category { get; set; }
    public required string Brand { get; set; }
}