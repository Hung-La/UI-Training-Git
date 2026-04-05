using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace AsyncCommand
{
    internal abstract class AsyncCommandBase<T> : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        private readonly Action<T> _excute;
        private readonly Predicate<T> _canExcute;

        public bool CanExecute(object? parameter)
        {
            try
            {
                return _canExcute == null ? true : _canExcute((T)parameter);
            }
            catch
            {
                return true; 
            }
        }

        public async void Execute(object? parameter)
        {
            await ExecuteAsync(parameter);
        }

        protected abstract Task ExecuteAsync(object? parameter);
    }
}
