using Feane.Models.Common;

namespace Feane.Models;

public class Product:BaseEntity
{
    public string Title { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string Image  { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; }
}