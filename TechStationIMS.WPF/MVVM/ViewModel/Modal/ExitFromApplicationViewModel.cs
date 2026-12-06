using System.Windows;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class ExitFromApplicationViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigationService;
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
        public RelayCommand ExitFromApplicationCommand { get; set; }
        public RelayCommand CancelExitFromApplicationCommand { get; set; }

        public ExitFromApplicationViewModel(IModalNavigationService modalNavigationService)
        {
            _modalNavigationService = modalNavigationService;

            Message = "Ви впевнені, що хочете вийти з додатку?";

            ExitFromApplicationCommand = new RelayCommand(o => ExitFromApplication(), o => true);
            CancelExitFromApplicationCommand = new RelayCommand(o => CloseModal(), o => true);
            _modalNavigationService = modalNavigationService;
        }

        private void ExitFromApplication()
        {
            Application.Current.Shutdown();
        }

        private void CloseModal()
        {
            _modalNavigationService.CloseModal();
        }
    }
}
