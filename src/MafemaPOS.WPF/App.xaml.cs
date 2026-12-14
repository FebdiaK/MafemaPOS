using MafemaPOS.Application.CashMovements;
using MafemaPOS.Application.CashRegister;
using MafemaPOS.Application.Categories;
using MafemaPOS.Application.Interfaces;
using MafemaPOS.Application.Products;
using MafemaPOS.Application.PurchasePayments;
using MafemaPOS.Application.Purchases;
using MafemaPOS.Application.Reports;
using MafemaPOS.Application.Reports.Interfaces;
using MafemaPOS.Application.Sales;
using MafemaPOS.Application.Suppliers;
using MafemaPOS.Infrastructure.Persistence;
using MafemaPOS.Infrastructure.Repositories;
using MafemaPOS.WPF.Services;
using MafemaPOS.WPF.ViewModels;
using MafemaPOS.WPF.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;

namespace MafemaPOS.WPF;

public partial class App : System.Windows.Application
{
    private IHost? _host;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                string connectionString =
                    $"Data Source={DatabasePaths.GetDatabaseFilePath()}";

                // Persistencia
                services.AddDbContextFactory<AppDbContext>(
                    options =>
                    {
                        options.UseSqlite(connectionString);
                    });

                // Repositorios
                services.AddTransient<IProductRepository, ProductRepository>();
                services.AddTransient<ICategoryRepository, CategoryRepository>();
                services.AddTransient<ISaleRepository, SaleRepository>();
                services.AddTransient<ISupplierRepository, SupplierRepository>();
                services.AddTransient<IPurchaseRepository, PurchaseRepository>();
                services.AddTransient<ICashMovementRepository, CashMovementRepository>();
                services.AddTransient<IPurchasePaymentRepository, PurchasePaymentRepository>();
                services.AddTransient<ICashRegisterRepository, CashRegisterRepository>();
                services.AddTransient<IReportRepository, ReportRepository>();

                // Servicios de aplicación
                services.AddTransient<IProductService, ProductService>();
                services.AddTransient<ICategoryService, CategoryService>();
                services.AddSingleton<IConfirmationService, MessageBoxConfirmationService>();
                services.AddTransient<ISaleService, SaleService>();
                services.AddTransient<ISupplierService, SupplierService>();
                services.AddTransient<IPurchaseService, PurchaseService>();
                services.AddTransient<ICashMovementService, CashMovementService>();
                services.AddTransient<IPurchasePaymentService, PurchasePaymentService>();
                services.AddTransient<ICashRegisterService, CashRegisterService>();
                services.AddTransient<IReportService, ReportService>();

                // Presentación
                services.AddTransient<SalesViewModel>();
                services.AddTransient<SalesWindow>();

                services.AddTransient<ProductsViewModel>();
                services.AddTransient<ProductManagerPage>();

                services.AddTransient<CategoriesViewModel>();
                services.AddTransient<CategoriesPage>();

                services.AddTransient<SalesHistoryViewModel>();
                services.AddTransient<SalesHistoryPage>();

                services.AddTransient<SuppliersViewModel>();
                services.AddTransient<SuppliersPage>();

                services.AddTransient<PurchasesViewModel>();
                services.AddTransient<PurchasesPage>();

                services.AddTransient<CashMovementsViewModel>();
                services.AddTransient<CashMovementsPage>();

                services.AddTransient<CashRegisterViewModel>();
                services.AddTransient<CashRegisterPage>();

                services.AddTransient<PurchasePaymentsPage>();
                services.AddTransient<PurchasePaymentsViewModel>();

                services.AddTransient<ReportsViewModel>();
                services.AddTransient<ReportsPage>();

            })
            .Build();

        await _host.StartAsync();

        // Ventana inicial: Ventas
        SalesWindow salesWindow = _host.Services.GetRequiredService<SalesWindow>();
        MainWindow = salesWindow;
        salesWindow.Show();
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        if (_host is not null)
        {
            await _host.StopAsync();
            _host.Dispose();
        }

        base.OnExit(e);
    }
}