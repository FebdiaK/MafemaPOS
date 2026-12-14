
namespace MafemaPOS.Application.Purchases;

public class PurchaseFormDto
{
    public int SupplierId { get; set; }

    public DateTime ReceivedAt { get; set; }

    public string? Notes { get; set; }

    public List<PurchaseDetailFormDto> Details { get; set; } = new();
}
