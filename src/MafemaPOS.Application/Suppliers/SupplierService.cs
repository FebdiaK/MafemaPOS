using MafemaPOS.Application.Interfaces;
using MafemaPOS.Domain.Entities;

namespace MafemaPOS.Application.Suppliers;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _supplierRepository;

    public SupplierService(ISupplierRepository supplierRepository)
    {
        _supplierRepository = supplierRepository;
    }

    public async Task<IReadOnlyList<SupplierDto>> GetAllAsync(
        bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        var suppliers = await _supplierRepository.GetAllAsync(
            includeInactive,
            cancellationToken);

        return suppliers.Select(s => new SupplierDto
        {
            Id = s.Id,
            Name = s.Name,
            Phone = s.Phone,
            Notes = s.Notes,
            IsActive = s.IsActive
        }).ToList();
    }

    public async Task CreateAsync(
        SupplierFormDto supplier,
        CancellationToken cancellationToken = default)
    {
        string normalizedName = NormalizeName(supplier.Name);
        string? normalizedPhone = NormalizeOptionalValue(supplier.Phone);
        string? normalizedNotes = NormalizeOptionalValue(supplier.Notes);

        ValidateSupplier(normalizedName, normalizedPhone, normalizedNotes);

        bool nameExists = await _supplierRepository.NameExistsAsync(
            normalizedName,
            cancellationToken: cancellationToken);

        if (nameExists)
        {
            throw new InvalidOperationException(
                "Ya existe un proveedor con ese nombre.");
        }

        var newSupplier = new Supplier
        {
            Name = normalizedName,
            Phone = normalizedPhone,
            Notes = normalizedNotes,
            IsActive = true
        };

        await _supplierRepository.AddAsync(
            newSupplier,
            cancellationToken);
    }

    public async Task UpdateAsync(
        int id,
        SupplierFormDto supplier,
        CancellationToken cancellationToken = default)
    {
        string normalizedName = NormalizeName(supplier.Name);
        string? normalizedPhone = NormalizeOptionalValue(supplier.Phone);
        string? normalizedNotes = NormalizeOptionalValue(supplier.Notes);

        ValidateSupplier(normalizedName, normalizedPhone, normalizedNotes);

        var existingSupplier = await _supplierRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (existingSupplier is null)
        {
            throw new InvalidOperationException(
                "El proveedor que intentás modificar no existe.");
        }

        if (!existingSupplier.IsActive)
        {
            throw new InvalidOperationException(
                "No se puede modificar un proveedor inactivo.");
        }

        bool nameExists = await _supplierRepository.NameExistsAsync(
            normalizedName,
            excludedSupplierId: id,
            cancellationToken: cancellationToken);

        if (nameExists)
        {
            throw new InvalidOperationException(
                "Ya existe otro proveedor con ese nombre.");
        }

        existingSupplier.Name = normalizedName;
        existingSupplier.Phone = normalizedPhone;
        existingSupplier.Notes = normalizedNotes;

        await _supplierRepository.UpdateAsync(
            existingSupplier,
            cancellationToken);
    }

    public async Task DeactivateAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var supplier = await _supplierRepository.GetByIdAsync(
            id,
            cancellationToken);

        if (supplier is null)
        {
            throw new InvalidOperationException(
                "El proveedor que intentás desactivar no existe.");
        }

        if (!supplier.IsActive)
        {
            throw new InvalidOperationException(
                "El proveedor ya se encuentra inactivo.");
        }

        supplier.IsActive = false;

        await _supplierRepository.UpdateAsync(
            supplier,
            cancellationToken);
    }

    private static string NormalizeName(string? name)
    {
        return name?.Trim() ?? string.Empty;
    }

    private static string? NormalizeOptionalValue(string? value)
    {
        string? normalizedValue = value?.Trim();

        return string.IsNullOrWhiteSpace(normalizedValue)
            ? null
            : normalizedValue;
    }

    private static void ValidateSupplier(
        string name,
        string? phone,
        string? notes)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException(
                "El nombre del proveedor es obligatorio.");
        }

        if (name.Length > 150)
        {
            throw new InvalidOperationException(
                "El nombre del proveedor no puede superar los 150 caracteres.");
        }

        if (phone?.Length > 30)
        {
            throw new InvalidOperationException(
                "El teléfono no puede superar los 30 caracteres.");
        }

        if (notes?.Length > 500)
        {
            throw new InvalidOperationException(
                "Las observaciones no pueden superar los 500 caracteres.");
        }
    }
}