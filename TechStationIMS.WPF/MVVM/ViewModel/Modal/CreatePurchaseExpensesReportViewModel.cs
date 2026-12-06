using Microsoft.Win32;
using System.Collections.ObjectModel;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class CreatePurchaseExpensesReportViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ICreateReportsService _createReportsService;
        private readonly ILoadDataService _loadDataService;
        private DateTime _selectedStartDate;
        private DateTime _selectedEndDate;
        private string _selectedCategory;
        private bool _isOverlayVisible;
        private bool _isByCategories;
        public bool IsOverlayVisible
        {
            get => _isOverlayVisible;
            set
            {
                _isOverlayVisible = value;
                OnPropertyChanged(nameof(IsOverlayVisible));
            }
        }
        public bool IsByCategories
        {
            get => _isByCategories;
            set
            {
                _isByCategories = value;
                OnPropertyChanged(nameof(IsByCategories));
            }
        }
        public DateTime SelectedStartDate
        {
            get => _selectedStartDate;
            set
            {
                _selectedStartDate = value;
                OnPropertyChanged(nameof(SelectedStartDate));
            }
        }
        public DateTime SelectedEndDate
        {
            get => _selectedEndDate;
            set
            {
                _selectedEndDate = value;
                OnPropertyChanged(nameof(SelectedEndDate));
            }
        }
        public ObservableCollection<Part_category> PartCategories { get; set; }
        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged(nameof(SelectedCategory));
            }
        }
        public RelayCommand CreateReportCommand { get; set; }
        public RelayCommand CancelCreateCommand { get; set; }

        public CreatePurchaseExpensesReportViewModel(IModalNavigationService modalNavigation,
                                                     ICreateReportsService createReportsService,
                                                     ILoadDataService loadDataService)
        {
            _modalNavigation = modalNavigation;
            _createReportsService = createReportsService;
            _loadDataService = loadDataService;

            SelectedStartDate = DateTime.Now;
            SelectedEndDate = DateTime.Now;

            _modalNavigation.ModalOpened += OnModalOpened;

            CreateReportCommand = new RelayCommand(async o => await CreateReportAsync(), o => SelectedStartDate <= SelectedEndDate);
            CancelCreateCommand = new RelayCommand(o => CloseModal(), o => true);

            PartCategories = new ObservableCollection<Part_category>();

            _ = LoadComboBoxDataAsync();
        }

        private async Task LoadComboBoxDataAsync()
        {
            var categories = await _loadDataService.GetPartCategoriesAsync();
            PartCategories.Clear();
            foreach (var category in categories)
                PartCategories.Add(category);
        }

        private async Task CreateReportAsync()
        {
            IsOverlayVisible = true;

            if (IsByCategories == true)
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Title = "Сохранить PDF",
                    Filter = "PDF файлы (*.pdf)|*.pdf",
                    DefaultExt = ".pdf",
                    FileName = "Витрати_на_запчастини_по_категоріям.pdf"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    string filePath = saveFileDialog.FileName;

                    try
                    {
                        await _createReportsService.CreatePurchaseExpensesByCategoriesReport(filePath, SelectedStartDate, SelectedEndDate, SelectedCategory);

                        _modalNavigation.ShowMessage<SuccessMessageViewModel>(250, 300, $"Звіт успішно збережено!");
                    }
                    catch (Exception ex)
                    {
                        _modalNavigation.ShowMessage<ErrorMessageViewModel>(300, 400, $"Помилка при збереженні звіту: {ex.Message}");
                    }
                }
            }
            else
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Title = "Сохранить PDF",
                    Filter = "PDF файлы (*.pdf)|*.pdf",
                    DefaultExt = ".pdf",
                    FileName = "Витрати_на_запчастини.pdf"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    string filePath = saveFileDialog.FileName;

                    try
                    {
                        await _createReportsService.CreatePurchaseExpensesReport(filePath, SelectedStartDate, SelectedEndDate);

                        _modalNavigation.ShowMessage<SuccessMessageViewModel>(250, 300, $"Звіт успішно збережено!");
                    }
                    catch (Exception ex)
                    {
                        _modalNavigation.ShowMessage<ErrorMessageViewModel>(300, 400, $"Помилка при збереженні звіту: {ex.Message}");
                    }
                }
            }

            IsOverlayVisible = false;
            CloseModal();
        }

        private void CloseModal()
        {
            SelectedStartDate = DateTime.Now;
            SelectedEndDate = DateTime.Now;
            SelectedCategory = string.Empty;
            IsByCategories = false;

            _modalNavigation.CloseModal();
        }

        private async void OnModalOpened(object sender, EventArgs e)
        {
            await LoadComboBoxDataAsync();
        }
    }
}
