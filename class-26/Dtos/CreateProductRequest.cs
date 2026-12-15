using System.ComponentModel.DataAnnotations;

namespace learning_validation_mediatr.Dtos;

public class CreateProductRequest
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(10, ErrorMessage = "Name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; set; }
}
