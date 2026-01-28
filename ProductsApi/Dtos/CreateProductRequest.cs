using System.ComponentModel.DataAnnotations;
using ProductsApi.Validation;

namespace ProductsApi.Dtos;

public sealed class CreateProductRequest
{
    [NotWhiteSpace]
    public string Name { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal Price { get; set; }

    [NotWhiteSpace]
    public string Category { get; set; } = string.Empty;
}