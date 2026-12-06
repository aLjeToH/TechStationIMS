using System.Collections.ObjectModel;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class AddCategoryFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IAddDataService _addDataService;
        private readonly IGenerateCodeService _generateCodeService;
        private readonly ICodeByNameService _codeByNameService;
        public ObservableCollection<Storage_zone> Zones { get; set; }
        private string _categoryName;
        private string _selectedZone;
        private bool _isOverlayVisible;
        public bool IsOverlayVisible
        {
            get => _isOverlayVisible;
            set
            {
                _isOverlayVisible = value;
                OnPropertyChanged(nameof(IsOverlayVisible));
            }
        }
        public string CategoryName
        {
            get => _categoryName;
            set
            {
                _categoryName = value;
                OnPropertyChanged(nameof(CategoryName));
            }
        }
        public string SelectedZone
        {
            get => _selectedZone;
            set
            {
                _selectedZone = value;
                OnPropertyChanged(nameof(SelectedZone));
            }
        }

        public RelayCommand CancelAddCommand { get; set; }
        public RelayCommand AddCategoryCommand { get; set; }

        public AddCategoryFormViewModel(IModalNavigationService modalNavigation,
                                        IAddDataService addDataService,
                                        ILoadDataService loadDataService,
                                        IGenerateCodeService generateCodeService,
                                        ICodeByNameService codeByNameService)
        {
            _modalNavigation = modalNavigation;
            _loadDataService = loadDataService;
            _addDataService = addDataService;
            _generateCodeService = generateCodeService;
            _codeByNameService = codeByNameService;

            CancelAddCommand = new RelayCommand(o => CloseModal(), o => true);
            AddCategoryCommand = new RelayCommand(async o => await AddCategoryAsync(), o => true);

            Zones = new ObservableCollection<Storage_zone>();

            _modalNavigation.ModalOpened += OnModalOpened;

            _ = LoadComboBoxDataAsync();
        }

        private async Task AddCategoryAsync()
        {
            try
            {
                IsOverlayVisible = true;

                var requiredFields = new (string FieldValue, string FieldName)[]
                {
                    (CategoryName, "Назва"),
                    (SelectedZone, "Зона"),
                };

                foreach (var (value, name) in requiredFields)
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Поле '{name}' є обов'язковим.");
                        return;
                    }
                }

                var newCategory = new Part_category(
                    await _generateCodeService.GeneratePartCategoryCodeAsync(),
                    CategoryName,
                    await _codeByNameService.GetZoneCodeByName(SelectedZone)
                );

                await _addDataService.AddCategoryAsync(newCategory);

                CategoryName = "";
                SelectedZone = "";

                _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Категорію успішно додано!");
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося додати категорію: {ex.Message}");
            }
            finally
            {
                IsOverlayVisible = false;
            }
        }

        private async void CloseModal()
        {
            CategoryName = string.Empty;
            SelectedZone = string.Empty;

            _modalNavigation.CloseModal();
        }

        private async Task LoadComboBoxDataAsync()
        {
            var zones = await _loadDataService.GetStorageZonesAsync();
            Zones.Clear();
            foreach (var zone in zones)
            {
                Zones.Add(zone);
            }
        }

        private async void OnModalOpened(object sender, EventArgs e)
        {
            await LoadComboBoxDataAsync();
        }
    }
}
