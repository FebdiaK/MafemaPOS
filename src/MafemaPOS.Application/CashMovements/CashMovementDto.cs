
using MafemaPOS.Domain.Enums;

namespace MafemaPOS.Application.CashMovements;

public class CashMovementDto
{
    public int Id { get; set; }

    public CashMovementType Type { get; set; }

    public DateTime OccurredAt { get; set; }

    public string Category { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public PaymentMethod PaymentMethod { get; set; }
}
