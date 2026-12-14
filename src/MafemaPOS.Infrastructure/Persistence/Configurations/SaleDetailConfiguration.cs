using MafemaPOS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MafemaPOS.Infrastructure.Persistence.Configurations;

public class SaleDetailConfiguration : IEntityTypeConfiguration<SaleDetail>
{
    public void Configure(EntityTypeBuilder<SaleDetail> builder)
    {
        builder.ToTable("SaleDetails");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.ProductName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(d => d.Quantity)
            .HasPrecision(18, 3)
            .IsRequired();

        builder.Property(d => d.UnitPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(d => d.UnitCostPrice)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(d => d.Subtotal)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasOne(d => d.Product)
            .WithMany()
            .HasForeignKey(d => d.ProductId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}