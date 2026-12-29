using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShiftTally.Core;
using ShiftTally.Core.Setup;

namespace ShiftTally.Data.Configurations;

/// <summary>Phần chung của mọi bảng thuộc về xưởng.</summary>
internal abstract class FactoryEntityConfiguration<T>(string tableName) : IEntityTypeConfiguration<T>
    where T : FactoryEntity
{
    protected string TableName => tableName;

    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.ToTable(tableName);
        builder.HasKey(entity => entity.Id).HasName($"pk_{tableName}");

        // Mã do code tạo. Không khai báo thì EF Core tưởng dòng con mới là dòng đã có sẵn.
        builder.Property(entity => entity.Id).ValueGeneratedNever();

        builder.HasOne<Factory>()
            .WithMany()
            .HasForeignKey(entity => entity.FactoryId)
            .HasConstraintName($"fk_{tableName}_factory")
            .OnDelete(DeleteBehavior.Restrict);

        ConfigureEntity(builder);
    }

    protected abstract void ConfigureEntity(EntityTypeBuilder<T> builder);

    /// <summary>
    /// Khóa ngoại gồm cả factory_id, vì PostgreSQL không áp dụng RLS khi kiểm tra khóa ngoại.
    /// </summary>
    protected void HasFactoryReference<TPrincipal>(
        EntityTypeBuilder<T> builder, string idPropertyName, string principalName)
        where TPrincipal : FactoryEntity =>
        builder.HasOne<TPrincipal>()
            .WithMany()
            .HasForeignKey(nameof(FactoryEntity.FactoryId), idPropertyName)
            .HasPrincipalKey(nameof(FactoryEntity.FactoryId), nameof(FactoryEntity.Id))
            .HasConstraintName($"fk_{tableName}_{principalName}")
            .OnDelete(DeleteBehavior.Restrict);

    /// <summary>Khóa (factory_id, id) để bảng khác tham chiếu tới.</summary>
    protected void IsReferenced(EntityTypeBuilder<T> builder) =>
        builder.HasAlternateKey(entity => new { entity.FactoryId, entity.Id }).HasName($"ux_{tableName}_factory");
}
