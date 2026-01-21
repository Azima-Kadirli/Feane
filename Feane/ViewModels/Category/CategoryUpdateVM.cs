using System.ComponentModel.DataAnnotations;

namespace Feane.ViewModels.Category;

public class CategoryUpdateVM
{
    public int Id { get; set; }
    [Microsoft.Build.Framework.Required]
    [MaxLength(50)]
    [MinLength(5)]
    public string Name { get; set; }
}