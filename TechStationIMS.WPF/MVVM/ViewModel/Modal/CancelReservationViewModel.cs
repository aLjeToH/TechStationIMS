using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class CancelReservationViewModel : Core.ViewModel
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
        public RelayCommand CancelReservationCommand { get; set; }
        public RelayCommand CancelCancelReservationCommand { get; set; }

        public CancelReservationViewModel(IModalNavigationService modalNavigation,
                                          IWarehouseStockMovementService warehouseStockMovementService)
        {
            _modalNavigation = modalNavigation;
            _warehouseStockMovementService = warehouseStockMovementService;

            Message = "Ви впевнені, що хочете скасувати це замовлення?";

            CancelReservationCommand = new RelayCommand(async o => await CancelReservation(), o => true);
            CancelCancelReservationCommand = new RelayCommand(o => CloseModal(), o => true);
        }

        private async Task CancelReservation()
        {
            try
            {
                IsOverlayVisible = true;

                await _warehouseStockMovementService.CancelReservationAsync(ReservationCode);

                _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 320, "Замовлення успішно скасовано!");
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося скасувати замовлення: {ex.Message}");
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
