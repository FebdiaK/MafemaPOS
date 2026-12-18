namespace MafemaPOS.Application.Sales;

public interface ISaleService
{
    Task<IReadOnlyList<SaleDto>> GetByDateRangeAsync(
    DateTime fromDate,
    DateTime toDate,
    CancellationToken cancellationToken = default);

    Task<SaleCreationResult> RegisterAsync(
        SaleFormDto form,
        CancellationToken cancellationToken = default);
}