using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class EditReservationStatusViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly IUpdateDataService _updateDataService;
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
        public Part_reservation PartReservation { get; set; }
        public RelayCommand ChangeStatusCommand { get; set; }
        public RelayCommand CancelChangeCommand { get; set; }

        public EditReservationStatusViewModel(IModalNavigationService modalNavigation,
                                              IUpdateDataService updateDataService)
        {
            _modalNavigation = modalNavigation;
            _updateDataService = updateDataService;

            Message = "Ви впевнені, що хочете змінити статус цього замовлення на 'Очікує видачі'?";

            ChangeStatusCommand = new RelayCommand(async o => await ChangeStatus(), o => true);
            CancelChangeCommand = new RelayCommand(o => CloseModal(), o => true);
        }

        private async Task ChangeStatus()
        {
            try
            {
                IsOverlayVisible = true;

                await _updateDataService.UpdateReservationStatusAsync(PartReservation);

                _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 320, "Статус успішно оновлено!");
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося оновити статус: {ex.Message}");
            }
            finally
            {
                IsOverlayVisible = false;
                CloseModal();
            }
        }

        private async void CloseModal()
        {
            PartReservation = null;

            _modalNavigation.CloseModal();
        }
    }
}
