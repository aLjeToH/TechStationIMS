using System.Collections.ObjectModel;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class AutoMoveBatchFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IWarehouseStockMovementService _warehouseStockMovementService;
        private string _message;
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
        public string Message
        {
            get => _message;
            set
            {
                _message = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<Part_batch> BatchesStore = new ObservableCollection<Part_batch>();
        public RelayCommand AutoMoveCommand { get; set; }
        public RelayCommand CancelMoveCommand { get; set; }

        public AutoMoveBatchFormViewModel(IModalNavigationService modalNavigation,
                                          ILoadDataService loadDataService,
                                          IWarehouseStockMovementService warehouseStockMovementService)
        {
            _modalNavigation = modalNavigation;
            _loadDataService = loadDataService;
            _warehouseStockMovementService = warehouseStockMovementService;

            Message = "Ви впевнені, що хочете автоматично розмістити запчастини по коміркам?\n\nІнформація по розподілу запчастин буде доступна в розділі 'Склад' -> 'Переміщення'.";

            AutoMoveCommand = new RelayCommand(async o => await AutoMoveBatch(), o => true);
            CancelMoveCommand = new RelayCommand(o => CloseModal(), o => true);
        }

        private async Task AutoMoveBatch()
        {
            try
            {
                IsOverlayVisible = true;

                var unallocatedBatches = BatchesStore.Where(b => b.Unallocated_batch_quantity > 0).ToList();
                if (!unallocatedBatches.Any()) return;

                var storageCells = (await _loadDataService.GetStorageCellsAsync())
                    .Where(sc => sc.Current_capacity < sc.Max_capacity)
                    .OrderBy(sc => sc.Current_capacity)
                    .ToList();

                bool allBatchesDistributed = true;

                foreach (var batch in unallocatedBatches)
                {
                    int remainingParts = batch.Unallocated_batch_quantity;

                    var allowedZoneCode = await _loadDataService.GetStorageZoneCodeByPartAsync(batch.Part_code);
                    if (string.IsNullOrEmpty(allowedZoneCode)) continue;

                    var allowedCells = storageCells
                        .Where(sc => sc.Zone_code == allowedZoneCode)
                        .ToList();

                    foreach (var cell in allowedCells)
                    {
                        if (remainingParts <= 0) break;

                        int availableSpace = cell.Max_capacity - cell.Current_capacity;
                        if (availableSpace <= 0) continue;

                        int partsToMove = Math.Min(remainingParts, availableSpace);

                        bool success = await _warehouseStockMovementService.DistributePartsToCellAsync(batch.Batch_code, cell.Zone_code, cell.Cell_code, partsToMove);
                        if (success)
                        {
                            remainingParts -= partsToMove;
                        }
                    }

                    if (remainingParts > 0)
                    {
                        _modalNavigation.ShowMessage<ErrorMessageViewModel>(300, 400, $"Попередження: не вистачило місця для партії '{batch.Part_name}', " +
                                                                                      $"залишилося {remainingParts} нерозподілених запчастин.");
                        allBatchesDistributed = false;
                    }

                    batch.Unallocated_batch_quantity = remainingParts;
                }

                if (allBatchesDistributed)
                {
                    _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 320, "Всі партії успішно розподілені!");
                }
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося розподілити запчастини: {ex.Message}");
            }
            finally
            {
                IsOverlayVisible = false;
                CloseModal();
            }
        }

        private async void CloseModal()
        {
            BatchesStore.Clear();

            _modalNavigation.CloseModal();
        }
    }
}
