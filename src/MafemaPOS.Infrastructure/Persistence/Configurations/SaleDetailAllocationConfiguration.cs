
using MafemaPOS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MafemaPOS.Infrastructure.Persistence.Configurations;

public class SaleDetailAllocationConfiguration
    : IEntityTypeConfiguration<SaleDetailAllocation>
{
    public void Configure(EntityTypeBuilder<SaleDetailAllocation> builder)
    {
        builder.ToTable("SaleDetailAllocations");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Quantity)
            .HasPrecision(18, 3)
            .IsRequired();

        builder.Property(a => a.UnitCostPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne(a => a.SaleDetail)
            .WithMany(d => d.Allocations)
            .HasForeignKey(a => a.SaleDetailId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.InventoryLayer)
            .WithMany()
            .HasForeignKey(a => a.InventoryLayerId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => a.SaleDetailId);

        builder.HasIndex(a => a.InventoryLayerId);
    }
}
