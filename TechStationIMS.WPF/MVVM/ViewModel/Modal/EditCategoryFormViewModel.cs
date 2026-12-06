using System.Collections.ObjectModel;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class EditCategoryFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly ICodeByNameService _codeByNameService;
        private readonly IUpdateDataService _updateDataService;
        private string _categoryCode;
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
        public string CategoryCode
        {
            get => _categoryCode;
            set
            {
                _categoryCode = value;
                OnPropertyChanged(nameof(CategoryCode));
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
        public ObservableCollection<Storage_zone> Zones { get; set; }

        public RelayCommand CloseModalCommand { get; set; }
        public RelayCommand EditCategoryCommand { get; private set; }
        public RelayCommand CancelEditCommand { get; private set; }

        public EditCategoryFormViewModel(IModalNavigationService modalNavigation,
                                         IUpdateDataService updateDataService,
                                         ILoadDataService loadDataService,
                                         ICodeByNameService codeByNameService)
        {
            _modalNavigation = modalNavigation;
            _updateDataService = updateDataService;
            _loadDataService = loadDataService;
            _codeByNameService = codeByNameService;

            EditCategoryCommand = new RelayCommand(async o => await EditCategoryAsync(), o => true);
            CancelEditCommand = new RelayCommand(o => CloseModal(), o => true);

            Zones = new ObservableCollection<Storage_zone>();

            _ = LoadComboBoxDataAsync();
        }

        private async Task EditCategoryAsync()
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

                Part_category updatedCategory = new Part_category(
                    CategoryCode,
                    CategoryName,
                    await _codeByNameService.GetZoneCodeByName(SelectedZone)
                );

                await _updateDataService.UpdatePartCategoryAsync(updatedCategory);

                _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Категорію успішно оновлено!");

                CloseModal();
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося оновити категорію: {ex.Message}");
            }
            finally
            {
                IsOverlayVisible = false;
            }
        }

        private void CloseModal()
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
    }
}
