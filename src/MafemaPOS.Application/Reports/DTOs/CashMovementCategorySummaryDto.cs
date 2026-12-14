namespace MafemaPOS.Application.Reports.DTOs;

public class CashMovementCategorySummaryDto
{
    public string Category { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public int MovementCount { get; set; }
}