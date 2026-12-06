using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Modal
{
    public class SuccessMessageViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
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

        public RelayCommand CloseMessageCommand { get; set; }

        public SuccessMessageViewModel(IModalNavigationService modalNavigation)
        {
            _modalNavigation = modalNavigation;

            CloseMessageCommand = new RelayCommand(o => _modalNavigation.CloseMessage(), o => true);
        }
    }
}
