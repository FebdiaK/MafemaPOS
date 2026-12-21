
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
using System.Windows.Threading;

namespace MafemaPOS.WPF;

public partial class App : System.Windows.Application
{
    private IHost? _host;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Mostrar pantalla de carga inmediatamente.
        var splash = new SplashWindow();

        MainWindow = splash;
        splash.Show();
        // Permitir que WPF dibuje el splash y comience sus animaciones.
        await splash.Dispatcher.InvokeAsync(
            () => { },
            DispatcherPriority.ApplicationIdle);

        await Task.Delay(300);

        try
        {
            splash.SetStatus("Preparando MafemaPOS...");

            // Construcción del Host y configuración de dependencias.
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

            splash.SetStatus("Iniciando servicios...");
            await _host.StartAsync();

            // Inicializar y actualizar la base de datos.

            splash.SetStatus("Aplicando actualizaciones de la base de datos...");

            await Task.Run(async () =>
            {
                await using var scope = _host.Services.CreateAsyncScope();

                var dbContextFactory = scope.ServiceProvider
                    .GetRequiredService<IDbContextFactory<AppDbContext>>();

                await using var dbContext =
                    await dbContextFactory.CreateDbContextAsync();

                await dbContext.Database.MigrateAsync();
            });

            // Preparar la ventana principal.
            splash.SetStatus("Iniciando pantalla de ventas...");

            SalesWindow salesWindow =
                _host.Services.GetRequiredService<SalesWindow>();

            // Mostrar la ventana principal antes de cerrar la pantalla de carga.
            MainWindow = salesWindow;
            salesWindow.Show();

            splash.Close();
        }
        catch (Exception ex)
        {
            splash.Close();

            MessageBox.Show(
                $"No se pudo iniciar MafemaPOS.\n\n" +
                $"Detalle del error:\n{ex}",
                "Error de inicialización",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            Shutdown();
        }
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
