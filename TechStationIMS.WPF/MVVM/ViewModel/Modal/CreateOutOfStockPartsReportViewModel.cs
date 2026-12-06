using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class CreateOutOfStockPartsReportViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ICreateReportsService _createReportsService;
        private readonly ILoadDataService _loadDataService;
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

        public CreateOutOfStockPartsReportViewModel(IModalNavigationService modalNavigation,
                                                     ICreateReportsService createReportsService,
                                                     ILoadDataService loadDataService)
        {
            _modalNavigation = modalNavigation;
            _createReportsService = createReportsService;
            _loadDataService = loadDataService;

            _modalNavigation.ModalOpened += OnModalOpened;

            CreateReportCommand = new RelayCommand(async o => await CreateReportAsync(), o => SelectedCategory != null);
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
                    FileName = "Відсутні_запчастини_по_категоріям.pdf"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    string filePath = saveFileDialog.FileName;

                    try
                    {
                        await _createReportsService.CreateOutOfStockPartsByCategoriesReport(filePath, SelectedCategory);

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
