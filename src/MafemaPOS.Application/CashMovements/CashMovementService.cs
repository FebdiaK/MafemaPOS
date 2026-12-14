
using MafemaPOS.Application.Interfaces;
using MafemaPOS.Domain.Entities;
using MafemaPOS.Domain.Enums;

namespace MafemaPOS.Application.CashMovements;

public class CashMovementService : ICashMovementService
{
    private readonly ICashMovementRepository _repository;

    public CashMovementService(
        ICashMovementRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<CashMovementDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var movements = await _repository.GetAllAsync(
            cancellationToken);

        return movements.Select(m => new CashMovementDto
        {
            Id = m.Id,
            Type = m.Type,
            OccurredAt = m.OccurredAt,
            Category = m.Category,
            Description = m.Description,
            Amount = m.Amount,
            PaymentMethod = m.PaymentMethod
        }).ToList();
    }

    public async Task CreateAsync(
        CashMovementFormDto input,
        CancellationToken cancellationToken = default)
    {
        if (!Enum.IsDefined(typeof(CashMovementType), input.Type))
        {
            throw new InvalidOperationException(
                "El tipo de movimiento seleccionado no es válido.");
        }

        if (input.OccurredAt == default)
        {
            throw new InvalidOperationException(
                "La fecha del movimiento es obligatoria.");
        }

        string category = input.Category?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(category))
        {
            throw new InvalidOperationException(
                "Debés ingresar una categoría.");
        }

        if (category.Length > 100)
        {
            throw new InvalidOperationException(
                "La categoría no puede superar los 100 caracteres.");
        }

        string description = input.Description?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new InvalidOperationException(
                "Debés ingresar una descripción.");
        }

        if (description.Length > 250)
        {
            throw new InvalidOperationException(
                "La descripción no puede superar los 250 caracteres.");
        }

        if (input.Amount <= 0)
        {
            throw new InvalidOperationException(
                "El importe debe ser mayor que cero.");
        }

        if (input.Amount != decimal.Round(input.Amount, 2))
        {
            throw new InvalidOperationException(
                "El importe admite como máximo dos decimales.");
        }

        if (!Enum.IsDefined(typeof(PaymentMethod), input.PaymentMethod) ||
            input.PaymentMethod == PaymentMethod.Other)
        {
            throw new InvalidOperationException(
                "El medio de pago debe ser efectivo o transferencia.");
        }

        var movement = new CashMovement
        {
            Type = input.Type,
            OccurredAt = input.OccurredAt,
            Category = category,
            Description = description,
            Amount = input.Amount,
            PaymentMethod = input.PaymentMethod
        };

        await _repository.AddAsync(
            movement,
            cancellationToken);
    }
}
