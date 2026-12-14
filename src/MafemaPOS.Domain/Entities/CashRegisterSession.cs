
namespace MafemaPOS.Domain.Entities;

public class CashRegisterSession
{
    public int Id { get; set; }

    public DateTime OpenedAt { get; set; }

    public decimal OpeningCash { get; set; }

    public string? OpeningNotes { get; set; }

    public DateTime? ClosedAt { get; set; }

    public decimal? ExpectedCashAtClose { get; set; }

    public decimal? CountedCashAtClose { get; set; }

    public decimal? Difference { get; set; }

    public string? ClosingNotes { get; set; }
}
