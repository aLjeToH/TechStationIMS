using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class DeleteFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly IDeleteDataService _deleteDataService;
        private string _message;
        public string Message
        {
            get => _message;
            set
            {
                _message = value;
                OnPropertyChanged();
            }
        }
        public Part? PartToDelete { get; set; }
        public Part_manufacturer? ManufacturerToDelete { get; set; }
        public Car_brand? BrandToDelete { get; set; }
        public Part_category? CategoryToDelete { get; set; }
        public Storage_zone? ZoneToDelete { get; set; }
        public Supplier? SupplierToDelete { get; set; }
        public Invoice? InvoiceToDelete { get; set; }
        public Storage_cell? CellToDelete { get; set; }
        public RelayCommand DeleteCommand { get; set; }
        public RelayCommand CancelDeleteCommand { get; set; }

        public DeleteFormViewModel(IModalNavigationService modalNavigation, IDeleteDataService deleteDataService)
        {
            _deleteDataService = deleteDataService;
            _modalNavigation = modalNavigation;

            DeleteCommand = new RelayCommand(async o => await DeleteAsync(), o => PartToDelete != null ||
                                                                                  ManufacturerToDelete != null ||
                                                                                  BrandToDelete != null ||
                                                                                  CategoryToDelete != null ||
                                                                                  ZoneToDelete != null ||
                                                                                  SupplierToDelete != null ||
                                                                                  InvoiceToDelete != null ||
                                                                                  CellToDelete != null);

            CancelDeleteCommand = new RelayCommand(o => CancelDelete(), o => true);
        }

        private async Task DeleteAsync()
        {
            if (PartToDelete != null)
            {
                try
                {
                    await _deleteDataService.DeletePartAsync(PartToDelete);
                    _modalNavigation.CloseModal();

                    _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Запчастину успішно видалено!");
                }
                catch (Exception ex)
                {
                    _modalNavigation.CloseModal();

                    _modalNavigation.ShowMessage<ErrorMessageViewModel>(350, 500, $"Не вдалося видалити запчастину: {ex.Message}");
                }
                finally
                {
                    PartToDelete = null;
                }
            }

            if (ManufacturerToDelete != null)
            {
                try
                {
                    await _deleteDataService.DeletePartManufacturerAsync(ManufacturerToDelete);
                    _modalNavigation.CloseModal();

                    _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Виробника успішно видалено!");
                }
                catch (Exception ex)
                {
                    _modalNavigation.CloseModal();

                    _modalNavigation.ShowMessage<ErrorMessageViewModel>(350, 500, $"Не вдалося видалити виробника: {ex.Message}");
                }
                finally
                {
                    ManufacturerToDelete = null;
                }
            }

            if (BrandToDelete != null)
            {
                try
                {
                    await _deleteDataService.DeleteCarBrandAsync(BrandToDelete);
                    _modalNavigation.CloseModal();

                    _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Марку автомобіля успішно видалено!");
                }
                catch (Exception ex)
                {
                    _modalNavigation.CloseModal();

                    _modalNavigation.ShowMessage<ErrorMessageViewModel>(350, 500, $"Не вдалося видалити марку автомобіля: {ex.Message}");
                }
                finally
                {
                    BrandToDelete = null;
                }
            }

            if (CategoryToDelete != null)
            {
                try
                {
                    await _deleteDataService.DeletePartCategoryAsync(CategoryToDelete);
                    _modalNavigation.CloseModal();

                    _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Категорію успішно видалено!");
                }
                catch (Exception ex)
                {
                    _modalNavigation.CloseModal();

                    _modalNavigation.ShowMessage<ErrorMessageViewModel>(350, 500, $"Не вдалося видалити категорію: {ex.Message}");
                }
                finally
                {
                    CategoryToDelete = null;
                }
            }

            if (ZoneToDelete != null)
            {
                try
                {
                    await _deleteDataService.DeleteStorageZoneAsync(ZoneToDelete);
                    _modalNavigation.CloseModal();

                    _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Складську зону успішно видалено!");
                }
                catch (Exception ex)
                {
                    _modalNavigation.CloseModal();

                    _modalNavigation.ShowMessage<ErrorMessageViewModel>(350, 500, $"Не вдалося видалити складську зону: {ex.Message}");
                }
                finally
                {
                    ZoneToDelete = null;
                }
            }

            if (SupplierToDelete != null)
            {
                try
                {
                    await _deleteDataService.DeleteSupplierAsync(SupplierToDelete);
                    _modalNavigation.CloseModal();

                    _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Постачальника успішно видалено!");
                }
                catch (Exception ex)
                {
                    _modalNavigation.CloseModal();

                    _modalNavigation.ShowMessage<ErrorMessageViewModel>(350, 500, $"Не вдалося видалити постачальника: {ex.Message}");
                }
                finally
                {
                    SupplierToDelete = null;
                }
            }

            if (InvoiceToDelete != null)
            {
                try
                {
                    await _deleteDataService.DeleteInvoiceAsync(InvoiceToDelete);
                    _modalNavigation.CloseModal();

                    _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Накладну успішно видалено!");
                }
                catch (Exception ex)
                {
                    _modalNavigation.CloseModal();

                    _modalNavigation.ShowMessage<ErrorMessageViewModel>(350, 500, $"Не вдалося видалити накладну: {ex.Message}");
                }
                finally
                {
                    InvoiceToDelete = null;
                }
            }

            if (CellToDelete != null)
            {
                try
                {
                    await _deleteDataService.DeleteCellAsync(CellToDelete);
                    _modalNavigation.CloseModal();

                    _modalNavigation.ShowMessage<SuccessMessageViewModel>(200, 270, "Комірку успішно видалено!");
                }
                catch (Exception ex)
                {
                    _modalNavigation.CloseModal();

                    _modalNavigation.ShowMessage<ErrorMessageViewModel>(350, 500, $"Не вдалося видалити комірку: {ex.Message}");
                }
                finally
                {
                    CellToDelete = null;
                }
            }
        }

        private void CancelDelete()
        {
            PartToDelete = null;
            ManufacturerToDelete = null;
            BrandToDelete = null;
            CategoryToDelete = null;
            ZoneToDelete = null;
            SupplierToDelete = null;
            InvoiceToDelete = null;
            CellToDelete = null;

            _modalNavigation.CloseModal();
        }
    }
}
