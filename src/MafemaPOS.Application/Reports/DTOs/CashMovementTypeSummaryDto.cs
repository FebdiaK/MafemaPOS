using MafemaPOS.Domain.Enums;

namespace MafemaPOS.Application.Reports.DTOs;

public class CashMovementTypeSummaryDto
{
    public CashMovementType Type { get; set; }

    public decimal TotalAmount { get; set; }

    public int MovementCount { get; set; }
}