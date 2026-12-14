
using MafemaPOS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MafemaPOS.Infrastructure.Persistence.Configurations;

public class PurchasePaymentConfiguration
    : IEntityTypeConfiguration<PurchasePayment>
{
    public void Configure(EntityTypeBuilder<PurchasePayment> builder)
    {
        builder.ToTable("PurchasePayments");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.PaidAt)
            .IsRequired();

        builder.Property(p => p.Amount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(p => p.PaymentMethod)
            .IsRequired();

        builder.Property(p => p.Notes)
            .HasMaxLength(250);

        builder.HasOne(p => p.Purchase)
            .WithMany(p => p.Payments)
            .HasForeignKey(p => p.PurchaseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.PurchaseId);

        builder.HasIndex(p => p.PaidAt);
    }
}
