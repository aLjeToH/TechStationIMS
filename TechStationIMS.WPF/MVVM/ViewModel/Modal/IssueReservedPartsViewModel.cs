using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class IssueReservedPartsViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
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
        public string ReservationCode { get; set; }
        public RelayCommand IssuePartsCommand { get; set; }
        public RelayCommand CancelIssueCommand { get; set; }

        public IssueReservedPartsViewModel(IModalNavigationService modalNavigation,
                                           IWarehouseStockMovementService warehouseStockMovementService)
        {
            _modalNavigation = modalNavigation;
            _warehouseStockMovementService = warehouseStockMovementService;

            Message = "Ви впевнені, що хочете видати це замовлення?";

            IssuePartsCommand = new RelayCommand(async o => await IssueParts(), o => true);
            CancelIssueCommand = new RelayCommand(o => CloseModal(), o => true);
        }

        private async Task IssueParts()
        {
            try
            {
                IsOverlayVisible = true;

                await _warehouseStockMovementService.IssueReservedPartsAsync(ReservationCode);

                _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 320, "Замовлення успішно видано!");
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося видати замовлення: {ex.Message}");
            }
            finally
            {
                IsOverlayVisible = false;
                CloseModal();
            }
        }

        private async void CloseModal()
        {
            ReservationCode = string.Empty;

            _modalNavigation.CloseModal();
        }
    }
}
