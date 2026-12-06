using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class EditSupplierFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly IUpdateDataService _updateDataService;
        private string _supplierCode;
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
        public string SupplierCode
        {
            get => _supplierCode;
            set
            {
                _supplierCode = value;
                OnPropertyChanged(nameof(SupplierCode));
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

        public RelayCommand CancelEditCommand { get; set; }
        public RelayCommand EditSupplierCommand { get; set; }

        public EditSupplierFormViewModel(IModalNavigationService modalNavigation,
                                      IUpdateDataService updateDataService)
        {
            _modalNavigation = modalNavigation;
            _updateDataService = updateDataService;

            CancelEditCommand = new RelayCommand(o => CloseModal(), o => true);
            EditSupplierCommand = new RelayCommand(async o => await EditSupplierAsync(), o => true);
        }

        private async Task EditSupplierAsync()
        {
            try
            {
                IsOverlayVisible = true;

                var requiredFields = new (string FieldValue, string FieldName)[]
                {
                    (SupplierName, "Назва"),
                    (SupplierPhoneNumber, "Номер телефона")
                };

                foreach (var (value, name) in requiredFields)
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Поле '{name}' є обов'язковим.");
                        return;
                    }
                }

                var updatedSupplier = new Supplier(
                    SupplierCode,
                    SupplierName,
                    SupplierPhoneNumber
                );

                await _updateDataService.UpdateSupplierAsync(updatedSupplier);

                SupplierName = "";
                SupplierPhoneNumber = "";

                _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Постачальника успішно оновлено!");

                CloseModal();
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося оновити постачальника: {ex.Message}");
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
