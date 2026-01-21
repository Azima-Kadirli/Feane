using Feane.Models.Common;

namespace Feane.Models;

public class Category:BaseEntity
{
    public string Name { get; set; }
    public ICollection<Product> Products { get; set; }
}