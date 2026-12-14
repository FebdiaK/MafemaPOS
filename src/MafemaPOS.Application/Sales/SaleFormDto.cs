namespace MafemaPOS.Application.Sales;

public class SaleFormDto
{
    public IReadOnlyList<SaleDetailFormDto> Details { get; set; }
        = new List<SaleDetailFormDto>();

    public IReadOnlyList<SalePaymentFormDto> Payments { get; set; }
        = new List<SalePaymentFormDto>();
}