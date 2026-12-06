using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Parts
{
    public class PartsInfoViewModel : Core.ViewModel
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
        public RelayCommand SelectPartsTabCommand { get; }
        public RelayCommand SelectManufacturersTabCommand { get; }
        public RelayCommand SelectBrandsTabCommand { get; }
        public RelayCommand SelectCategoriesTabCommand { get; }

        public PartsInfoViewModel(ITableNavigationService tableNavigation)
        {
            _tableNavigation = tableNavigation;

            // Commands to open the Tables
            SelectPartsTabCommand = new RelayCommand(o => CurrentTab = "Parts", o => true);
            SelectManufacturersTabCommand = new RelayCommand(o => CurrentTab = "Manufacturers", o => true);
            SelectBrandsTabCommand = new RelayCommand(o => CurrentTab = "Brands", o => true);
            SelectCategoriesTabCommand = new RelayCommand(o => CurrentTab = "Categories", o => true);

            Mediator.Instance.PartButtonChanged += OnTabButtonChanged;
            Mediator.Instance.PartsTabButtonChanged += OnTabButtonChanged;

            CurrentTab = "Parts";
        }

        private void NavigateToTable(string tabName)
        {
            switch (tabName)
            {
                case "Parts":
                    _tableNavigation.NavigateTo<PartsTableViewModel>();
                    break;
                case "Manufacturers":
                    _tableNavigation.NavigateTo<ManufacturersTableViewModel>();
                    break;
                case "Brands":
                    _tableNavigation.NavigateTo<BrandsTableViewModel>();
                    break;
                case "Categories":
                    _tableNavigation.NavigateTo<CategoriesTableViewModel>();
                    break;
            }
        }

        private void OnTabButtonChanged(string button)
        {
            CurrentTab = button;
        }
    }
}
