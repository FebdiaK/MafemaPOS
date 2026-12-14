namespace MafemaPOS.Application.Sales;

public class SaleCreationResult
{
    public bool Succeeded { get; private set; }
    public int? SaleId { get; private set; }
    public string? ErrorMessage { get; private set; }

    private SaleCreationResult()
    {
    }

    public static SaleCreationResult Success(int saleId)
    {
        return new SaleCreationResult
        {
            Succeeded = true,
            SaleId = saleId
        };
    }

    public static SaleCreationResult Failure(string errorMessage)
    {
        return new SaleCreationResult
        {
            Succeeded = false,
            ErrorMessage = errorMessage
        };
    }
}