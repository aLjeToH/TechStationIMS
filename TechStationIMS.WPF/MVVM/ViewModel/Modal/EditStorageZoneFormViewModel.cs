using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class EditStorageZoneFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly IUpdateDataService _updateDataService;
        private string _zoneCode;
        private string _zoneName;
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
        public string ZoneCode
        {
            get => _zoneCode;
            set
            {
                _zoneCode = value;
                OnPropertyChanged(nameof(ZoneCode));
            }
        }
        public string ZoneName
        {
            get => _zoneName;
            set
            {
                _zoneName = value;
                OnPropertyChanged(nameof(ZoneName));
            }
        }

        public RelayCommand CancelEditCommand { get; set; }
        public RelayCommand EditZoneCommand { get; set; }

        public EditStorageZoneFormViewModel(IModalNavigationService modalNavigation,
                                            IUpdateDataService updateDataService)
        {
            _modalNavigation = modalNavigation;
            _updateDataService = updateDataService;

            CancelEditCommand = new RelayCommand(o => CloseModal(), o => true);
            EditZoneCommand = new RelayCommand(async o => await EditZoneAsync(), o => true);
        }

        private async Task EditZoneAsync()
        {
            try
            {
                IsOverlayVisible = true;

                var requiredFields = new (string FieldValue, string FieldName)[]
                {
                    (ZoneName, "Назва")
                };

                foreach (var (value, name) in requiredFields)
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Поле '{name}' є обов'язковим.");
                        return;
                    }
                }

                var updatedZone = new Storage_zone(
                    ZoneCode,
                    ZoneName
                );

                await _updateDataService.UpdateStorageZoneAsync(updatedZone);

                ZoneName = "";

                _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Складську зону успішно оновлено!");

                CloseModal();
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося оновити складську зону: {ex.Message}");
            }
            finally
            {
                IsOverlayVisible = false;
            }
        }

        private void CloseModal()
        {
            ZoneName = string.Empty;

            _modalNavigation.CloseModal();
        }
    }
}
