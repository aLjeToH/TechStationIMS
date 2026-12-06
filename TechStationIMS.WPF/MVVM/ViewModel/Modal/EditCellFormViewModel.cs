using System.Collections.ObjectModel;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class EditCellFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IUpdateDataService _updateDataService;
        private readonly IValidationService _validationService;
        private string _cellCode;
        private string _zoneCode;
        private int _maxCapacity;
        private int _currentCapacity;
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
        public string ZoneCode
        {
            get => _zoneCode;
            set
            {
                _zoneCode = value;
                OnPropertyChanged(nameof(ZoneCode));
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
        public int CurrentCapacity
        {
            get => _currentCapacity;
            set
            {
                _currentCapacity = value;
                OnPropertyChanged(nameof(MaxCapacity));
            }
        }
        public RelayCommand CloseModalCommand { get; set; }
        public RelayCommand EditCellCommand { get; private set; }
        public RelayCommand CancelEditCommand { get; private set; }

        public EditCellFormViewModel(IModalNavigationService modalNavigation,
                                     IUpdateDataService updateDataService,
                                     ILoadDataService loadDataService,
                                     IValidationService validationService)
        {
            _modalNavigation = modalNavigation;
            _updateDataService = updateDataService;
            _loadDataService = loadDataService;
            _validationService = validationService;

            EditCellCommand = new RelayCommand(async o => await EditCellAsync(), o => true);
            CancelEditCommand = new RelayCommand(o => CloseModal(), o => true);
        }

        private async Task EditCellAsync()
        {
            try
            {
                IsOverlayVisible = true;

                var validationResult = await _validationService.ValidateUpdateCellAsync(ZoneCode, CellCode, MaxCapacity);
                if (!validationResult.IsValid)
                {
                    _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, validationResult.ErrorMessage);
                    return;
                }

                Storage_cell updatedCell = new Storage_cell(ZoneCode, CellCode, MaxCapacity);

                await _updateDataService.UpdateCellAsync(updatedCell);

                _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Комірку успішно оновлено!");

                CloseModal();
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося оновити комірку: {ex.Message}");
            }
            finally
            {
                IsOverlayVisible = false;
            }
        }

        private void CloseModal()
        {
            CellCode = string.Empty;
            ZoneCode = string.Empty;
            MaxCapacity = 0;

            _modalNavigation.CloseModal();
        }
    }
}
