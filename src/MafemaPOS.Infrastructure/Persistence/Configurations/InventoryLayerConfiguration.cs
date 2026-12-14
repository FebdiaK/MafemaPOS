
using MafemaPOS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MafemaPOS.Infrastructure.Persistence.Configurations;

public class InventoryLayerConfiguration
    : IEntityTypeConfiguration<InventoryLayer>
{
    public void Configure(EntityTypeBuilder<InventoryLayer> builder)
    {
        builder.ToTable("InventoryLayers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.InitialQuantity)
            .HasPrecision(18, 3)
            .IsRequired();

        builder.Property(x => x.RemainingQuantity)
            .HasPrecision(18, 3)
            .IsRequired();

        builder.Property(x => x.UnitCostPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne(x => x.Product)
            .WithMany(p => p.InventoryLayers)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(layer => layer.PurchaseDetail)
            .WithOne(detail => detail.InventoryLayer)
            .HasForeignKey<InventoryLayer>(layer => layer.PurchaseDetailId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.ProductId,
            x.CreatedAt
        });
    }
}
