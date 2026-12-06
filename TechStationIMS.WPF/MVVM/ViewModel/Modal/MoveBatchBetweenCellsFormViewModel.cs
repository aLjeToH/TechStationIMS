using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class MoveBatchBetweenCellsFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IWarehouseStockMovementService _warehouseStockMovementService;
        public ObservableCollection<Storage_cell> Cells { get; set; }

        private string _batchQuantity;
        private string _selectedCell;
        private bool _isOverlayVisible;
        public string ZoneCode { get; set; }
        public string BatchCode { get; set; }
        public string FromCell { get; set; }
        public Storage_cell CurrentCell { get; set; }
        public bool IsOverlayVisible
        {
            get => _isOverlayVisible;
            set
            {
                _isOverlayVisible = value;
                OnPropertyChanged(nameof(IsOverlayVisible));
            }
        }
        public string BatchQuantity
        {
            get => _batchQuantity;
            set
            {
                _batchQuantity = value;
                OnPropertyChanged(nameof(BatchQuantity));
            }
        }
        public string SelectedCell
        {
            get => _selectedCell;
            set
            {
                _selectedCell = value;
                OnPropertyChanged(nameof(SelectedCell));
            }
        }
        public RelayCommand CancelMoveCommand { get; }
        public RelayCommand MoveBatchBetweenCellsCommand { get; }

        public MoveBatchBetweenCellsFormViewModel(IModalNavigationService modalNavigation,
                                                  ILoadDataService loadDataService,
                                                  IWarehouseStockMovementService warehouseStockMovementService)
        {
            _modalNavigation = modalNavigation;
            _loadDataService = loadDataService;
            _warehouseStockMovementService = warehouseStockMovementService;

            CancelMoveCommand = new RelayCommand(o => CloseModal(), o => true);
            MoveBatchBetweenCellsCommand = new RelayCommand(async o => await MoveBatchBetweenCellsAsync(), o => true);

            Cells = new ObservableCollection<Storage_cell>();

            _modalNavigation.ModalOpened += OnModalOpened;
        }

        private async Task MoveBatchBetweenCellsAsync()
        {
            try
            {
                IsOverlayVisible = true;

                var requiredFields = new (string FieldValue, string FieldName)[]
                {
                    (BatchQuantity, "Кількість"),
                    (SelectedCell, "Нова комірка")
                };

                foreach (var (value, name) in requiredFields)
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Поле '{name}' є обов'язковим.");
                        return;
                    }
                }

                if (!int.TryParse(BatchQuantity, out int quantity) || quantity <= 0)
                {
                    _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, "Введена некоректна кількість.");
                    return;
                }

                string cellCode = CleanSelectedCell(SelectedCell.ToString());
                string zoneCode = await _loadDataService.GetStorageZoneCodeByCellCodeAsync(cellCode);
                bool success = await _warehouseStockMovementService.MovePartsBetweenCellsAsync(BatchCode, CurrentCell.Zone_code, CurrentCell.Cell_code, zoneCode, cellCode, quantity);

                if (success)
                {
                    _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Запчастини успішно переміщені!");
                    CloseModal();
                }
                else
                {
                    _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, "Помилка переміщення запчастин.");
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
            BatchQuantity = string.Empty;
            SelectedCell = string.Empty;
            ZoneCode = string.Empty;
            BatchCode = string.Empty;

            _modalNavigation.CloseModal();
        }

        private async Task LoadComboBoxDataAsync()
        {
            var cells = await _loadDataService.GetStorageCellsAsync();
            Cells.Clear();
            foreach (var cell in cells)
            {
                if (cell.Cell_code != CurrentCell.Cell_code && cell.Zone_code != CurrentCell.Zone_code)
                    Cells.Add(cell);
            }
        }

        private async void OnModalOpened(object sender, EventArgs e)
        {
            await LoadComboBoxDataAsync();
        }

        private string CleanSelectedCell(string cellCode)
        {
            if (string.IsNullOrEmpty(cellCode))
                return cellCode;

            return Regex.Replace(cellCode, @"\s?\(.*?\)", "");
        }
    }
}
