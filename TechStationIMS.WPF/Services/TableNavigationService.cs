using TechStationIMS.WPF.Core;

namespace TechStationIMS.WPF.Services
{
    public interface ITableNavigationService
    {
        ViewModel CurrentTable { get; }
        void NavigateTo<T>() where T : ViewModel;
    }

    public class TableNavigationService : ObservableObject, ITableNavigationService
    {
        private readonly Func<Type, ViewModel> _viewModelFactory;
        private ViewModel _currentTable;

        public ViewModel CurrentTable
        {
            get => _currentTable;
            private set
            {
                _currentTable = value;
                OnPropertyChanged();
            }
        }

        public TableNavigationService(Func<Type, ViewModel> viewModelFactory)
        {
            _viewModelFactory = viewModelFactory;
        }

        public void NavigateTo<TViewModel>() where TViewModel : ViewModel
        {
            // Navigation
            ViewModel viewModel = _viewModelFactory.Invoke(typeof(TViewModel));
            CurrentTable = viewModel;
        }
    }
}
