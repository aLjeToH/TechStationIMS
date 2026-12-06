using System.Collections.ObjectModel;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class AddCellFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IAddDataService _addDataService;
        private readonly ICodeByNameService _codeByNameService;
        private readonly IValidationService _validationService;
        public ObservableCollection<Storage_zone> Zones { get; set; }
        private string _cellCode;
        private string _selectedZone;
        private int _maxCapacity;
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
        public string CellCode
        {
            get => _cellCode;
            set
            {
                _cellCode = value;
                OnPropertyChanged(nameof(CellCode));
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
        public int MaxCapacity
        {
            get => _maxCapacity;
            set
            {
                _maxCapacity = value;
                OnPropertyChanged(nameof(MaxCapacity));
            }
        }
        public RelayCommand CancelAddCommand { get; set; }
        public RelayCommand AddCellCommand { get; set; }

        public AddCellFormViewModel(IModalNavigationService modalNavigation,
                                    IAddDataService addDataService,
                                    ILoadDataService loadDataService,
                                    ICodeByNameService codeByNameService,
                                    IValidationService validationService)
        {
            _modalNavigation = modalNavigation;
            _loadDataService = loadDataService;
            _addDataService = addDataService;
            _codeByNameService = codeByNameService;
            _validationService = validationService;

            CancelAddCommand = new RelayCommand(o => CloseModal(), o => true);
            AddCellCommand = new RelayCommand(async o => await AddCellAsync(), o => true);

            MaxCapacity = 0;
            Zones = new ObservableCollection<Storage_zone>();

            _modalNavigation.ModalOpened += OnModalOpened;

            _ = LoadComboBoxDataAsync();
        }

        private async Task AddCellAsync()
        {
            try
            {
                IsOverlayVisible = true;

                string zoneCode = await _codeByNameService.GetZoneCodeByName(SelectedZone);

                var validationResult = await _validationService.ValidateAddCellAsync(zoneCode, CellCode, MaxCapacity);
                if (!validationResult.IsValid)
                {
                    _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, validationResult.ErrorMessage);
                    return;
                }

                var newCell = new Storage_cell(zoneCode, CellCode, MaxCapacity);
                await _addDataService.AddCellAsync(newCell);

                CellCode = "";
                SelectedZone = "";
                MaxCapacity = 0;

                _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Комірку успішно додано!");
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося додати комірку: {ex.Message}");
            }
            finally
            {
                IsOverlayVisible = false;
            }
        }

        private async void CloseModal()
        {
            CellCode = string.Empty;
            SelectedZone = string.Empty;
            MaxCapacity = 0;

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
