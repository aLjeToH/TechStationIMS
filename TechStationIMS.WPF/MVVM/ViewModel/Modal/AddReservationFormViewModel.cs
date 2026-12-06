using System.Collections.ObjectModel;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class AddReservationFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IWarehouseStockMovementService _warehouseStockMovementService;
        private readonly ICodeByNameService _codeByNameService;
        public ObservableCollection<Part> Parts { get; set; }
        private string _partsQuantity;
        private string _selectedPart;
        private string _mechanicName;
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
        public string PartsQuantity
        {
            get => _partsQuantity;
            set
            {
                _partsQuantity = value;
                OnPropertyChanged(nameof(PartsQuantity));
            }
        }
        public string SelectedPart
        {
            get => _selectedPart;
            set
            {
                _selectedPart = value;
                OnPropertyChanged(nameof(SelectedPart));
            }
        }
        public string MechanicName
        {
            get => _mechanicName;
            set
            {
                _mechanicName = value;
                OnPropertyChanged(nameof(MechanicName));
            }
        }
        public RelayCommand CancelReserveCommand { get; }
        public RelayCommand ReservePartsCommand { get; }

        public AddReservationFormViewModel(IModalNavigationService modalNavigation,
                                           ILoadDataService loadDataService,
                                           IWarehouseStockMovementService warehouseStockMovementService,
                                           ICodeByNameService codeByNameService)
        {
            _modalNavigation = modalNavigation;
            _loadDataService = loadDataService;
            _warehouseStockMovementService = warehouseStockMovementService;
            _codeByNameService = codeByNameService;

            CancelReserveCommand = new RelayCommand(o => CloseModal(), o => true);
            ReservePartsCommand = new RelayCommand(async o => await ReservePartsAsync(), o => true);

            Parts = new ObservableCollection<Part>();

            _modalNavigation.ModalOpened += OnModalOpened;
        }

        private async Task ReservePartsAsync()
        {
            try
            {
                IsOverlayVisible = true;

                var requiredFields = new (string FieldValue, string FieldName)[]
                {
                    (MechanicName, "Хто резервує"),
                    (PartsQuantity, "Кількість"),
                    (SelectedPart, "Запчастина")
                };

                foreach (var (value, name) in requiredFields)
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Поле '{name}' є обов'язковим.");
                        return;
                    }
                }

                if (!int.TryParse(PartsQuantity, out int quantity) || quantity <= 0)
                {
                    _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, "Введена некоректна кількість.");
                    return;
                }

                string partCode = await _codeByNameService.GetPartCodeBySKU(SelectedPart);
                bool success = await _warehouseStockMovementService.CreateReservationAsync(MechanicName, partCode, quantity);

                if (success)
                {
                    _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Запчастини успішно зарезервовані!");
                    CloseModal();
                }
                else
                {
                    _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, "Помилка резервації.");
                }
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, "Помилка: " + ex.Message);
            }
            finally
            {
                IsOverlayVisible = false;
            }
        }

        private void CloseModal()
        {
            MechanicName = string.Empty;
            SelectedPart = string.Empty;
            PartsQuantity = string.Empty;

            _modalNavigation.CloseModal();
        }

        private async Task LoadComboBoxDataAsync()
        {
            var parts = await _loadDataService.GetPartsAsync();
            Parts.Clear();
            foreach (var part in parts)
            {
                Parts.Add(part);
            }
        }

        private async void OnModalOpened(object sender, EventArgs e)
        {
            await LoadComboBoxDataAsync();
        }
    }
}
