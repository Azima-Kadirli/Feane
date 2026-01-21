using Feane.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Feane.Configuration;

public class CategoryConfiguration:IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.Property(e => e.Name).IsRequired().HasMaxLength(50);
        builder.HasMany(e => e.Products).WithOne(e => e.Category).HasForeignKey(e => e.CategoryId).HasPrincipalKey(e => e.Id).OnDelete(DeleteBehavior.Cascade);
        
    }
    
}