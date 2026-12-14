
namespace MafemaPOS.Application.CashRegister;

public class CashRegisterHistoryDto
{
    public int Id { get; set; }

    public DateTime OpenedAt { get; set; }

    public decimal OpeningCash { get; set; }

    public DateTime ClosedAt { get; set; }

    public decimal ExpectedCash { get; set; }

    public decimal CountedCash { get; set; }

    public decimal Difference { get; set; }

    public string? OpeningNotes { get; set; }

    public string? ClosingNotes { get; set; }
}
