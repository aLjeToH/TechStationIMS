using Microsoft.Win32;
using System.Windows;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.ViewModel.Modal;
using TechStationIMS.WPF.Services;
using TechStationIMS.WPF.View.Windows;

namespace TechStationIMS.WPF.MVVM.ViewModel.Reports
{
    public class ReportsViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ICreateReportsService _createReportsService;
        private readonly ILoadDataService _loadDataService;
        public RelayCommand SupplierDeliveryReportCommand { get; set; }
        public RelayCommand SupplierDeliveryByCategoriesReportCommand { get; set; }
        public RelayCommand AvailablePartsReportCommand { get; set; }
        public RelayCommand AvailablePartsByCategoriesReportCommand { get; set; }
        public RelayCommand OutOfStockPartsReportCommand { get; set; }
        public RelayCommand OutOfStockPartsByCategoriesReportCommand { get; set; }
        public RelayCommand PurchaseExpensesReportCommand { get; set; }
        public RelayCommand PurchaseExpensesByCategoriesReportCommand { get; set; }

        public ReportsViewModel(IModalNavigationService modalNavigationService,
                                ICreateReportsService createReportsService,
                                ILoadDataService loadDataService)
        {
            _modalNavigation = modalNavigationService;
            _createReportsService = createReportsService;
            _loadDataService = loadDataService;

            SupplierDeliveryReportCommand = new RelayCommand(o => CreateSupplierDeliveryReport(), o => true);
            SupplierDeliveryByCategoriesReportCommand = new RelayCommand(o => CreateSupplierDeliveryByCategoriesReport(), o => true);
            AvailablePartsReportCommand = new RelayCommand(async o => await CreateAvailablePartsReport(), o => true);
            AvailablePartsByCategoriesReportCommand = new RelayCommand(o => CreateAvailablePartsByCategoriesReport(), o => true);
            OutOfStockPartsReportCommand = new RelayCommand(async o => await CreateOutOfStockPartsReport(), o => true);
            OutOfStockPartsByCategoriesReportCommand = new RelayCommand(o => CreateOutOfStockPartsByCategoriesReport(), o => true);
            PurchaseExpensesReportCommand = new RelayCommand(o => CreatePurchaseExpensesReport(), o => true);
            PurchaseExpensesByCategoriesReportCommand = new RelayCommand(o => CreatePurchaseExpensesByCategoriesReport(), o => true);
        }

        private async Task CreateAvailablePartsReport()
        {
            var mainWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
            mainWindow?.ShowOverlay();

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Title = "Сохранить PDF",
                Filter = "PDF файлы (*.pdf)|*.pdf",
                DefaultExt = ".pdf",
                FileName = "Наявні_запчастини.pdf"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                string filePath = saveFileDialog.FileName;

                try
                {
                    await _createReportsService.CreateAvailablePartsReport(filePath);

                    _modalNavigation.ShowMessage<SuccessMessageViewModel>(250, 300, $"Звіт успішно збережено!");
                }
                catch (Exception ex)
                {
                    _modalNavigation.ShowMessage<ErrorMessageViewModel>(300, 400, $"Помилка при збереженні звіту: {ex.Message}");
                }
            }

            mainWindow?.HideOverlay();
        }

        private void CreateAvailablePartsByCategoriesReport()
        {
            var createViewModel = new CreateAvailablePartsReportViewModel(_modalNavigation, _createReportsService, _loadDataService)
            {
                IsByCategories = true
            };

            _modalNavigation.ShowModal(260, 570, createViewModel);
        }

        private async Task CreateOutOfStockPartsReport()
        {
            var mainWindow = Application.Current.Windows.OfType<MainWindow>().FirstOrDefault();
            mainWindow?.ShowOverlay();

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Title = "Сохранить PDF",
                Filter = "PDF файлы (*.pdf)|*.pdf",
                DefaultExt = ".pdf",
                FileName = "Відсутні_запчастини.pdf"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                string filePath = saveFileDialog.FileName;

                try
                {
                    await _createReportsService.CreateOutOfStockPartsReport(filePath);

                    _modalNavigation.ShowMessage<SuccessMessageViewModel>(250, 300, $"Звіт успішно збережено!");
                }
                catch (Exception ex)
                {
                    _modalNavigation.ShowMessage<ErrorMessageViewModel>(300, 400, $"Помилка при збереженні звіту: {ex.Message}");
                }
            }

            mainWindow?.HideOverlay();
        }

        private void CreateOutOfStockPartsByCategoriesReport()
        {
            var createViewModel = new CreateOutOfStockPartsReportViewModel(_modalNavigation, _createReportsService, _loadDataService)
            {
                IsByCategories = true
            };

            _modalNavigation.ShowModal(260, 570, createViewModel);
        }

        private void CreateSupplierDeliveryReport()
        {
            var createViewModel = new CreateSupplierDeliveryReportViewModel(_modalNavigation, _createReportsService, _loadDataService)
            {
                IsByCategories = false
            };

            _modalNavigation.ShowModal(260, 570, createViewModel);
        }

        private void CreateSupplierDeliveryByCategoriesReport()
        {
            var createViewModel = new CreateSupplierDeliveryReportViewModel(_modalNavigation, _createReportsService, _loadDataService)
            {
                IsByCategories = true
            };


            _modalNavigation.ShowModal(300, 570, createViewModel);
        }

        private void CreatePurchaseExpensesReport()
        {
            var createViewModel = new CreatePurchaseExpensesReportViewModel(_modalNavigation, _createReportsService, _loadDataService)
            {
                IsByCategories = false
            };

            _modalNavigation.ShowModal(260, 570, createViewModel);
        }

        private void CreatePurchaseExpensesByCategoriesReport()
        {
            var createViewModel = new CreatePurchaseExpensesReportViewModel(_modalNavigation, _createReportsService, _loadDataService)
            {
                IsByCategories = true
            };

            _modalNavigation.ShowModal(300, 570, createViewModel);
        }
    }
}
