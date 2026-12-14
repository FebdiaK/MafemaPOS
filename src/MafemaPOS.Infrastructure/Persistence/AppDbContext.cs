using MafemaPOS.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MafemaPOS.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Sale> Sales => Set<Sale>();

    public DbSet<SaleDetail> SaleDetails => Set<SaleDetail>();

    public DbSet<SalePayment> SalePayments => Set<SalePayment>();
    public DbSet<InventoryLayer> InventoryLayers => Set<InventoryLayer>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseDetail> PurchaseDetails => Set<PurchaseDetail>();
    public DbSet<SaleDetailAllocation> SaleDetailAllocations => Set<SaleDetailAllocation>();

    public DbSet<CashMovement> CashMovements => Set<CashMovement>();
    public DbSet<PurchasePayment> PurchasePayments => Set<PurchasePayment>();
    public DbSet<CashRegisterSession> CashRegisterSessions => Set<CashRegisterSession>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);
    }
}