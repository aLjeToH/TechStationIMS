using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class AddSupplierFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly IAddDataService _addDataService;
        private readonly IGenerateCodeService _generateCodeService;
        private string _supplierName;
        private string _supplierPhoneNumber;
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
        public string SupplierName
        {
            get => _supplierName;
            set
            {
                _supplierName = value;
                OnPropertyChanged(nameof(SupplierName));
            }
        }
        public string SupplierPhoneNumber
        {
            get => _supplierPhoneNumber;
            set
            {
                _supplierPhoneNumber = value;
                OnPropertyChanged(nameof(SupplierPhoneNumber));
            }
        }

        public RelayCommand CancelAddCommand { get; set; }
        public RelayCommand AddSupplierCommand { get; set; }

        public AddSupplierFormViewModel(IModalNavigationService modalNavigation,
                                       IAddDataService addDataService,
                                       IGenerateCodeService generateCodeService)
        {
            _modalNavigation = modalNavigation;
            _addDataService = addDataService;
            _generateCodeService = generateCodeService;

            CancelAddCommand = new RelayCommand(o => CloseModal(), o => true);
            AddSupplierCommand = new RelayCommand(async o => await AddSupplierAsync(), o => true);
        }

        private async Task AddSupplierAsync()
        {
            try
            {
                IsOverlayVisible = true;

                var requiredFields = new (string FieldValue, string FieldName)[]
                {
                    (SupplierName, "Назва"),
                    (SupplierPhoneNumber, "Номер телефону")
                };

                foreach (var (value, name) in requiredFields)
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Поле '{name}' є обов'язковим.");
                        return;
                    }
                }

                string supplierCode = await _generateCodeService.GenerateSupplierCodeAsync();

                var newSupplier = new Supplier(
                    supplierCode,
                    SupplierName,
                    SupplierPhoneNumber
                );

                await _addDataService.AddSupplierAsync(newSupplier);

                SupplierName = "";
                SupplierPhoneNumber = "";

                _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Постачальника успішно додано!");
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося додати постачальника: {ex.Message}");
            }
            finally
            {
                IsOverlayVisible = false;
            }
        }

        private void CloseModal()
        {
            SupplierName = string.Empty;
            SupplierPhoneNumber = string.Empty;

            _modalNavigation.CloseModal();
        }
    }
}
