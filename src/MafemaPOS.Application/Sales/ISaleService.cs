namespace MafemaPOS.Application.Sales;

public interface ISaleService
{
    Task<IReadOnlyList<SaleDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<SaleCreationResult> RegisterAsync(
        SaleFormDto form,
        CancellationToken cancellationToken = default);
}