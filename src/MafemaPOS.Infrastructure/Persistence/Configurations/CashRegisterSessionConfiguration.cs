
using MafemaPOS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MafemaPOS.Infrastructure.Persistence.Configurations;

public class CashRegisterSessionConfiguration
    : IEntityTypeConfiguration<CashRegisterSession>
{
    public void Configure(EntityTypeBuilder<CashRegisterSession> builder)
    {
        builder.ToTable("CashRegisterSessions");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.OpenedAt)
            .IsRequired();

        builder.Property(s => s.OpeningCash)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(s => s.OpeningNotes)
            .HasMaxLength(250);

        builder.Property(s => s.ExpectedCashAtClose)
            .HasPrecision(18, 2);

        builder.Property(s => s.CountedCashAtClose)
            .HasPrecision(18, 2);

        builder.Property(s => s.Difference)
            .HasPrecision(18, 2);

        builder.Property(s => s.ClosingNotes)
            .HasMaxLength(250);

        // Garantiza que solamente pueda existir una caja abierta.
        builder.HasIndex(s => s.ClosedAt)
            .IsUnique()
            .HasFilter("ClosedAt IS NULL");
    }
}
