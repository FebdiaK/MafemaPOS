using MafemaPOS.Domain.Enums;

namespace MafemaPOS.Application.Reports.DTOs;

public class SupplierPaymentSummaryDto
{
    public PaymentMethod Method { get; set; }

    public decimal TotalAmount { get; set; }

    public int PaymentCount { get; set; }
}