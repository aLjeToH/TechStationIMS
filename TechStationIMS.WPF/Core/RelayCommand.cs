using System.Windows.Input;

namespace TechStationIMS.WPF.Core
{
    public class RelayCommand : ICommand
    {
        private readonly Func<object, Task>? _executeAsync;
        private readonly Predicate<object> _canExecute;
        private readonly Action<object> _execute;

        public RelayCommand(Action<object> execute, Predicate<object> canExecute)
        {
            _executeAsync = null;
            _canExecute = canExecute;
            _execute = execute;
        }

        public RelayCommand(Func<object, Task> executeAsync, Predicate<object> canExecute)
        {
            _executeAsync = executeAsync ?? throw new ArgumentNullException(nameof(executeAsync));
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object? parameter)
        {
            return _canExecute(parameter);
        }

        public async void Execute(object parameter)
        {
            if (_executeAsync != null)
            {
                await _executeAsync(parameter);
            }
            else
            {
                _execute(parameter);
            }
        }
    }
}
