using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShiftTally.Core.Setup;

namespace ShiftTally.Data.Configurations;

internal sealed class ProductConfiguration() : FactoryEntityConfiguration<Product>("products")
{
    protected override void ConfigureEntity(EntityTypeBuilder<Product> builder)
    {
        IsReferenced(builder);
        builder.Property(product => product.Code).HasMaxLength(50);
        builder.Property(product => product.Name).HasMaxLength(200);
        builder.HasIndex(product => new { product.FactoryId, product.Code })
            .IsUnique()
            .HasDatabaseName("ux_products_code");
    }
}
