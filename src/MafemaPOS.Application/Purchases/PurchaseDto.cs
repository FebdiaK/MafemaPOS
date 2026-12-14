
namespace MafemaPOS.Application.Purchases;

public class PurchaseDto
{
    public int Id { get; set; }

    public int SupplierId { get; set; }

    public string SupplierName { get; set; } = string.Empty;

    public DateTime ReceivedAt { get; set; }

    public decimal Total { get; set; }

    public string? Notes { get; set; }

    public List<PurchaseDetailDto> Details { get; set; } = new();
}
