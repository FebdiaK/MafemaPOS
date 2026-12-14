
namespace MafemaPOS.Application.Purchases;

public class PurchaseDetailFormDto
{
    public int ProductId { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitCostPrice { get; set; }
}
