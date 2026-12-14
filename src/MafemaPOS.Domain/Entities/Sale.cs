using MafemaPOS.Domain.Enums;

namespace MafemaPOS.Domain.Entities;

public class Sale
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; }

    public decimal Total { get; set; }

    public SaleStatus Status { get; set; } = SaleStatus.Completed;

    public ICollection<SaleDetail> Details { get; set; }
        = new List<SaleDetail>();

    public ICollection<SalePayment> Payments { get; set; }
        = new List<SalePayment>();
}