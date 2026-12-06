using System.Text.Json;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Importers;
namespace DarkKitchen.JsonImporter;
public class JsonProductImporter : IProductImporter
{
    public string Name => "JSON Importer";
    public IEnumerable<Product> ImportProducts(string source)
    {
        var json = File.ReadAllText(source);
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        var productDtos = JsonSerializer.Deserialize<List<JsonProductDto>>(json, options)
            ?? throw new InvalidOperationException("Could not deserialize JSON file.");

        return productDtos.Select(dto => new Product
        {
            Code = dto.Code,
            Name = dto.Name,
            Description = dto.Description,
            CommercialLine = Enum.Parse<CommercialLine>(dto.CommercialLine),
            Category = Enum.Parse<Category>(dto.Category),
            Photos = dto.Photos,
            Price = dto.Price,
            IsActive = dto.IsActive
        });
    }
}

internal sealed class JsonProductDto
{
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string CommercialLine { get; set; } = null!;
    public string Category { get; set; } = null!;
    public List<string> Photos { get; set; } = [];
    public decimal Price { get; set; }
    public bool IsActive { get; set; } = true;
}
