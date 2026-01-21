using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Feane.ViewModels.Product;

public class ProductUpdateVM
{
    public int Id { get; set; }
    [Microsoft.Build.Framework.Required]
    [MaxLength(50)]
    [MinLength(5)]
    public string Title { get; set; }
    [Microsoft.Build.Framework.Required]
    [MaxLength(50)]
    [MinLength(5)]
    public string Description { get; set; }
    [Microsoft.Build.Framework.Required]
    [Precision(10,2)]
    public decimal Price { get; set; }
    [Required]
    public IFormFile? Image  { get; set; }
    public int CategoryId { get; set; }
}