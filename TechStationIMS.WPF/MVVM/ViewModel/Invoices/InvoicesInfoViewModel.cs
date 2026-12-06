using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Invoices
{
    public class InvoicesInfoViewModel : Core.ViewModel
    {
        private ITableNavigationService _tableNavigation;
        public ITableNavigationService TableNavigation
        {
            get => _tableNavigation;
            set
            {
                _tableNavigation = value;
                OnPropertyChanged();
            }
        }
        private string _currentTab;
        public string CurrentTab
        {
            get => _currentTab;
            set
            {
                _currentTab = value;
                OnPropertyChanged(nameof(CurrentTab));
                NavigateToTable(_currentTab);
            }
        }

        // Commands to open the Tables
        public RelayCommand SelectInvoicesTabCommand { get; }
        public RelayCommand SelectSuppliersTabCommand { get; }

        public InvoicesInfoViewModel(ITableNavigationService tableNavigation)
        {
            _tableNavigation = tableNavigation;

            // Commands to open the Tables
            SelectInvoicesTabCommand = new RelayCommand(o => CurrentTab = "InvoicesTable", o => true);
            SelectSuppliersTabCommand = new RelayCommand(o => CurrentTab = "SuppliersTable", o => true);

            Mediator.Instance.InvoiceButtonChanged += OnTabButtonChanged;

            CurrentTab = "InvoicesTable";
        }

        private void NavigateToTable(string tabName)
        {
            switch (tabName)
            {
                case "InvoicesTable":
                    _tableNavigation.NavigateTo<InvoicesTableViewModel>();
                    break;
                case "SuppliersTable":
                    _tableNavigation.NavigateTo<SuppliersTableViewModel>();
                    break;
            }
        }

        public void OnTabButtonChanged(string tabName)
        {
            CurrentTab = tabName;
        }
    }
}
