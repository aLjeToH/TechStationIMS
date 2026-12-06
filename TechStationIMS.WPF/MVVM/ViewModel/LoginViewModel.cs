using System.Windows;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.View.Windows;
using TechStationIMS.WPF.MVVM.ViewModel.Modal;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel
{
    public class LoginViewModel : Core.ViewModel
    {
        private readonly IAuthorizationService _authService;
        private readonly IModalNavigationService _modalNavigationService;
        private readonly INavigationService _navigationService;
        private string _loginText;
        private string _passwordText;
        public string LoginText
        {
            get => _loginText;
            set
            {
                _loginText = value;
                OnPropertyChanged(nameof(LoginText));
            }
        }
        public string PasswordText
        {
            get => _passwordText;
            set
            {
                _passwordText = value;
                OnPropertyChanged(nameof(PasswordText));
            }
        }

        public RelayCommand LoginCommand { get; set; }

        public LoginViewModel(IAuthorizationService authService,
                              IModalNavigationService modalNavigationService,
                              INavigationService navigationService)
        {
            _authService = authService;
            _modalNavigationService = modalNavigationService;
            _navigationService = navigationService;

            LoginCommand = new RelayCommand(async o => await LoginToApplication(), o => true);
        }

        private async Task LoginToApplication()
        {
            bool isAuthenticated = await _authService.AuthenticateUserAsync(LoginText, PasswordText);

            if (isAuthenticated)
            {
                _modalNavigationService.ShowMessageForLogin<SuccessMessageViewModel>(200, 300, "Ви успішно увійшли!");
                _modalNavigationService.CloseModal();

                Mediator.Instance.NotifyUserAuthenticated(LoginText);

                LoginText = null;
                PasswordText = null;

                Application.Current.Windows.OfType<LoginWindow>().FirstOrDefault()?.Close();
                _navigationService.ShowMainWindow();
            }
            else
            {
                _modalNavigationService.ShowMessageForLogin<ErrorMessageViewModel>(200, 300, "Невірний логін або пароль!");
            }
        }
    }
}
