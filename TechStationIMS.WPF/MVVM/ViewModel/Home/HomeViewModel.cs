namespace TechStationIMS.WPF.MVVM.ViewModel.Home
{
    public class HomeViewModel : Core.ViewModel
    {
        private string _user;
        private string _message;
        public string Message
        {
            get => _message;
            set
            {
                _message = value;
                OnPropertyChanged(nameof(Message));
            }
        }
        public string User
        {
            get => _user;
            set
            {
                _user = value;
                OnPropertyChanged(nameof(User));
            }
        }


        public HomeViewModel()
        {
            Mediator.Instance.UserAuthenticated += UserAuthenticated;

            Message = $"Ви увійшли як {User}.";
        }

        private void UserAuthenticated(string login)
        {
            if (login == "mechanic")
            {
                Message = "Ви увійшли як механік.";
            }
            if (login == "operator")
            {
                Message = "Ви увійшли як оператор.";
            }
            if (login == "manager")
            {
                Message = "Ви увійшли як менеджер.";
            }
            if (login == "admin")
            {
                Message = "Ви увійшли як адміністратор.";
            }
        }
    }
}
