using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.View.Windows;
using TechStationIMS.WPF.MVVM.ViewModel;
using TechStationIMS.WPF.MVVM.ViewModel.Home;
using TechStationIMS.WPF.MVVM.ViewModel.Invoices;
using TechStationIMS.WPF.MVVM.ViewModel.Modal;
using TechStationIMS.WPF.MVVM.ViewModel.Parts;
using TechStationIMS.WPF.MVVM.ViewModel.Reports;
using TechStationIMS.WPF.MVVM.ViewModel.Reservation;
using TechStationIMS.WPF.MVVM.ViewModel.Warehouse;
using TechStationIMS.WPF.Services;
using TechStationIMS.WPF.View.Windows;

namespace TechStationIMS.WPF
{
    public partial class App : Application
    {
        public readonly ServiceProvider _serviceProvider;

        public App()
        {
            IServiceCollection services = new ServiceCollection();

            services.AddSingleton<MainWindow>(provider => new MainWindow
            {
                DataContext = provider.GetRequiredService<MainViewModel>()
            });
            services.AddTransient<LoginWindow>(provider => new LoginWindow
            {
                DataContext = provider.GetRequiredService<LoginViewModel>()
            });

            // ViewModels
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<LoginViewModel>();
            // Home
            services.AddSingleton<HomeViewModel>();
            // Parts
            services.AddSingleton<PartsInfoViewModel>();
            services.AddSingleton<PartsTableViewModel>();
            services.AddSingleton<ManufacturersTableViewModel>();
            services.AddSingleton<BrandsTableViewModel>();
            services.AddSingleton<CategoriesTableViewModel>();
            // Warehouse
            services.AddSingleton<WarehouseInfoViewModel>();
            services.AddSingleton<PartStorageStockTableViewModel>();
            services.AddSingleton<StorageZonesTableViewModel>();
            services.AddSingleton<PartBatchesTableViewModel>();
            services.AddSingleton<StorageCellsTableViewModel>();
            services.AddSingleton<PartMovementTableViewModel>();
            // Reservation
            services.AddSingleton<PartsReservationInfoViewModel>();
            services.AddSingleton<ReservedPartsTableViewModel>();
            services.AddSingleton<PartsAwaitingIssuanceTableViewModel>();
            services.AddSingleton<IssuedPartsTableViewModel>();
            services.AddSingleton<CancelledReservationTableViewModel>();
            // Invoices
            services.AddSingleton<InvoicesInfoViewModel>();
            services.AddSingleton<InvoicesTableViewModel>();
            services.AddSingleton<SuppliersTableViewModel>();
            // Invoices
            services.AddSingleton<ReportsViewModel>();
            // Modal
            services.AddSingleton<AddPartFormViewModel>();
            services.AddSingleton<AddManufacturerFormViewModel>();
            services.AddSingleton<AddBrandFormViewModel>();
            services.AddSingleton<AddCategoryFormViewModel>();
            services.AddSingleton<AddStorageZoneFormViewModel>();
            services.AddSingleton<AddSupplierFormViewModel>();
            services.AddSingleton<AddInvoiceFormViewModel>();
            services.AddSingleton<AddCellFormViewModel>();
            services.AddSingleton<AddReservationFormViewModel>();

            services.AddSingleton<EditPartFormViewModel>();
            services.AddSingleton<EditManufacturerFormViewModel>();
            services.AddSingleton<EditBrandFormViewModel>();
            services.AddSingleton<EditCategoryFormViewModel>();
            services.AddSingleton<EditStorageZoneFormViewModel>();
            services.AddSingleton<EditSupplierFormViewModel>();
            services.AddSingleton<EditCellFormViewModel>();
            services.AddSingleton<EditReservationStatusViewModel>();

            services.AddSingleton<CreateAvailablePartsReportViewModel>();
            services.AddSingleton<CreateOutOfStockPartsReportViewModel>();
            services.AddSingleton<CreatePurchaseExpensesReportViewModel>();
            services.AddSingleton<CreateSupplierDeliveryReportViewModel>();
            services.AddSingleton<ExitFromUserViewModel>();
            services.AddSingleton<ExitFromApplicationViewModel>();
            services.AddSingleton<IssueReservedPartsViewModel>();
            services.AddSingleton<CancelReservationViewModel>();
            services.AddSingleton<MoveBatchBetweenCellsFormViewModel>();
            services.AddSingleton<AutoMoveBatchFormViewModel>();
            services.AddSingleton<MoveBatchToAllFormViewModel>();
            services.AddSingleton<MoveBatchFormViewModel>();
            services.AddSingleton<SuccessMessageViewModel>();
            services.AddSingleton<ErrorMessageViewModel>();
            services.AddSingleton<DeleteFormViewModel>();
            // Services
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<IMenuNavigationService, MenuNavigationService>();
            services.AddSingleton<IModalNavigationService, ModalNavigationService>();
            services.AddTransient<ITableNavigationService, TableNavigationService>();
            services.AddSingleton<ILoadDataService, LoadDataService>();
            services.AddSingleton<IFilterService, FilterService>();
            services.AddSingleton<IAddDataService, AddDataService>();
            services.AddSingleton<ICodeByNameService, CodeByNameService>();
            services.AddSingleton<IGenerateCodeService, GenerateCodeService>();
            services.AddSingleton<IUpdateDataService, UpdateDataService>();
            services.AddSingleton<IDeleteDataService, DeleteDataService>();
            services.AddSingleton<IValidationService, ValidationService>();
            services.AddSingleton<IWarehouseStockMovementService, WarehouseStockMovementService>();
            services.AddSingleton<IAuthorizationService, AuthorizationService>();
            services.AddSingleton<ICreateReportsService, CreateReportsService>();

            services.AddSingleton<Func<Type, ViewModel>>(serviceProvider => viewModelType => (ViewModel)serviceProvider.GetRequiredService(viewModelType));

            _serviceProvider = services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            var loginWindow = _serviceProvider.GetRequiredService<LoginWindow>();
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            loginWindow.Show();

            _serviceProvider.GetRequiredService<MainViewModel>();
            _serviceProvider.GetRequiredService<LoginViewModel>();
            _serviceProvider.GetRequiredService<HomeViewModel>();
            _serviceProvider.GetRequiredService<PartsInfoViewModel>();
            _serviceProvider.GetRequiredService<PartsTableViewModel>();
            _serviceProvider.GetRequiredService<ManufacturersTableViewModel>();
            _serviceProvider.GetRequiredService<BrandsTableViewModel>();
            _serviceProvider.GetRequiredService<CategoriesTableViewModel>();
            _serviceProvider.GetRequiredService<WarehouseInfoViewModel>();
            _serviceProvider.GetRequiredService<PartStorageStockTableViewModel>();
            _serviceProvider.GetRequiredService<StorageZonesTableViewModel>();
            _serviceProvider.GetRequiredService<PartBatchesTableViewModel>();
            _serviceProvider.GetRequiredService<StorageCellsTableViewModel>();
            _serviceProvider.GetRequiredService<PartMovementTableViewModel>();
            _serviceProvider.GetRequiredService<PartsReservationInfoViewModel>();
            _serviceProvider.GetRequiredService<ReservedPartsTableViewModel>();
            _serviceProvider.GetRequiredService<PartsAwaitingIssuanceTableViewModel>();
            _serviceProvider.GetRequiredService<IssuedPartsTableViewModel>();
            _serviceProvider.GetRequiredService<CancelledReservationTableViewModel>();
            _serviceProvider.GetRequiredService<InvoicesInfoViewModel>();
            _serviceProvider.GetRequiredService<InvoicesTableViewModel>();
            _serviceProvider.GetRequiredService<SuppliersTableViewModel>();
            _serviceProvider.GetRequiredService<ReportsViewModel>();

            base.OnStartup(e);
        }
    }
}
