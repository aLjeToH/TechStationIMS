using System.Collections.ObjectModel;
using System.Windows.Input;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class AddInvoiceFormViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly IAddDataService _addDataService;
        private readonly IGenerateCodeService _generateCodeService;
        private readonly ICodeByNameService _codeByNameService;
        private DateTime _selectedDate;
        private string _selectedSupplier;
        private string _selectedPart;
        private bool _isEmpty;
        public ObservableCollection<Supplier> Suppliers { get; set; }
        public ObservableCollection<Part> Parts { get; set; }
        private int _partQuantity;
        private double _partPrice;
        private ObservableCollection<Invoice_line> _lines;
        private Invoice_line _selectedLine;
        private bool _isOverlayVisible;
        public bool IsEmpty
        {
            get => _isEmpty;
            set
            {
                _isEmpty = value;
                OnPropertyChanged(nameof(IsEmpty));
            }
        }
        public bool IsOverlayVisible
        {
            get => _isOverlayVisible;
            set
            {
                _isOverlayVisible = value;
                OnPropertyChanged(nameof(IsOverlayVisible));
            }
        }
        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                _selectedDate = value;
                OnPropertyChanged(nameof(SelectedDate));
            }
        }
        public string SelectedSupplier
        {
            get => _selectedSupplier;
            set
            {
                _selectedSupplier = value;
                OnPropertyChanged(nameof(SelectedSupplier));
            }
        }
        public string SelectedPart
        {
            get => _selectedPart;
            set
            {
                _selectedPart = value;
                OnPropertyChanged(nameof(SelectedPart));
            }
        }
        public int PartQuantity
        {
            get => _partQuantity;
            set
            {
                _partQuantity = value;
                OnPropertyChanged(nameof(PartQuantity));
            }
        }
        public double PartPrice
        {
            get => _partPrice;
            set
            {
                _partPrice = value;
                OnPropertyChanged(nameof(PartPrice));
            }
        }
        public ObservableCollection<Invoice_line> Lines
        {
            get => _lines;
            set
            {
                _lines = value;
                OnPropertyChanged(nameof(Lines));
            }
        }
        public Invoice_line SelectedLine
        {
            get => _selectedLine;
            set
            {
                _selectedLine = value;
                OnPropertyChanged(nameof(SelectedLine));
                CommandManager.InvalidateRequerySuggested();
            }
        }
        public RelayCommand CancelAddCommand { get; set; }
        public RelayCommand AddInvoiceCommand { get; set; }
        public RelayCommand AddInvoiceLineCommand { get; set; }
        public RelayCommand DeleteInvoiceLineCommand { get; set; }

        public AddInvoiceFormViewModel(IModalNavigationService modalNavigation,
                                       IAddDataService addDataService,
                                       ILoadDataService loadDataService,
                                       IGenerateCodeService generateCodeService,
                                       ICodeByNameService codeByNameService)
        {
            _modalNavigation = modalNavigation;
            _loadDataService = loadDataService;
            _addDataService = addDataService;
            _generateCodeService = generateCodeService;
            _codeByNameService = codeByNameService;

            _modalNavigation.ModalOpened += OnModalOpened;

            CancelAddCommand = new RelayCommand(o => CloseModal(), o => true);
            AddInvoiceCommand = new RelayCommand(async o => await AddInvoiceAsync(), o => true);
            AddInvoiceLineCommand = new RelayCommand(async o => await AddInvoiceLineAsync(), o => true);
            DeleteInvoiceLineCommand = new RelayCommand(async o => await DeleteInvoiceLineAsync(), o => SelectedLine != null);

            SelectedDate = DateTime.Now;

            Suppliers = new ObservableCollection<Supplier>();
            Parts = new ObservableCollection<Part>();
            Lines = new ObservableCollection<Invoice_line>();

            IsEmpty = !Lines.Any();
        }

        private async Task AddInvoiceAsync()
        {
            try
            {
                IsOverlayVisible = true;

                var requiredFields = new (object FieldValue, string FieldName)[]
                {
                    (SelectedDate, "Дата"),
                    (SelectedSupplier, "Постачальник"),
                    (Lines, "Рядки")
                };

                foreach (var (value, name) in requiredFields)
                {
                    if (value == null || (value is string str && string.IsNullOrWhiteSpace(str)) || (value is ObservableCollection<Invoice_line> coll && coll.Count == 0))
                    {
                        if (name == "Рядки")
                        {
                            _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, "Накладна має мати хоча б 1 рядок!");
                        }
                        else
                        {
                            _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Поле '{name}' є обов'язковим.");
                        }
                        return;
                    }
                }

                string invoiceCode = await _generateCodeService.GenerateInvoiceCodeAsync();
                string supplierCode = await _codeByNameService.GetSupplierCodeByName(SelectedSupplier);

                var newInvoice = new Invoice(
                    invoiceCode,
                    SelectedDate,
                    supplierCode,
                    Lines
                );

                await _addDataService.AddInvoiceAsync(newInvoice);

                SelectedDate = DateTime.Now;
                SelectedSupplier = string.Empty;
                _lines.Clear();
                IsEmpty = !Lines.Any();

                _modalNavigation.ShowMessage<SuccessMessageViewModel>(250, 400, "Накладну успішно додано!\n\nДля розподілу запчастин на складі перейдіть в розділ 'Склад' -> 'Партії'.");
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Не вдалося додати накладну: {ex.Message}");
            }
            finally
            {
                IsOverlayVisible = false;
            }
        }

        private async Task LoadComboBoxDataAsync()
        {
            var suppliers = await _loadDataService.GetSuppliersAsync();
            Suppliers.Clear();
            foreach (var supplier in suppliers)
            {
                Suppliers.Add(supplier);
            }

            var parts = await _loadDataService.GetPartsAsync();
            Parts.Clear();
            foreach (var part in parts)
            {
                Parts.Add(part);
            }
        }

        private async Task AddInvoiceLineAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(SelectedPart) || PartQuantity <= 0 || PartPrice <= 0)
                {
                    IsOverlayVisible = true;
                    _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, "Заповніть всі поля коректно.");
                    return;
                }

                int newLineNumber = Lines.Count + 1;
                string invoiceCode = await _generateCodeService.GenerateInvoiceCodeAsync();

                string partName = SelectedPart;
                int startIndex = partName.LastIndexOf('(');

                if (startIndex != -1)
                {
                    partName = partName.Substring(0, startIndex).TrimEnd();
                }

                var newLine = new Invoice_line(
                    newLineNumber,
                    invoiceCode,
                    await _codeByNameService.GetPartCodeBySKU(SelectedPart),
                    await _codeByNameService.GetPartSKU(SelectedPart),
                    partName,
                    PartQuantity,
                    PartPrice
                );

                Lines.Add(newLine);
                IsEmpty = !Lines.Any();

                SelectedPart = string.Empty;
                PartQuantity = 0;
                PartPrice = 0;
            }
            catch (Exception ex)
            {
                IsOverlayVisible = true;
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Помилка при додаванні рядка: {ex.Message}");
            }
            finally
            {
                IsOverlayVisible = false;
            }
        }

        private async Task DeleteInvoiceLineAsync()
        {
            try
            {
                if (SelectedLine == null)
                {
                    _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, "Виберіть рядок для видалення.");
                    return;
                }

                Lines.Remove(SelectedLine);

                for (int i = 0; i < Lines.Count; i++)
                {
                    Lines[i] = new Invoice_line(i + 1, Lines[i].Invoice_code, Lines[i].Part_code, Lines[i].SKU_code, Lines[i].Part_name, Lines[i].Arrival_quantity, Lines[i].Purchase_price);
                }

                SelectedLine = null;

                IsEmpty = !Lines.Any();
            }
            catch (Exception ex)
            {
                _modalNavigation.ShowMessage<ErrorMessageViewModel>(250, 400, $"Помилка при видаленні рядка: {ex.Message}");
            }
        }

        private async void OnModalOpened(object sender, EventArgs e)
        {
            await LoadComboBoxDataAsync();
            IsEmpty = !Lines.Any();
        }

        private void CloseModal()
        {
            SelectedDate = DateTime.Now;
            SelectedSupplier = string.Empty;
            _lines.Clear();
            SelectedPart = string.Empty;
            PartQuantity = 0;
            PartPrice = 0;

            _modalNavigation.CloseModal();
        }
    }
}
