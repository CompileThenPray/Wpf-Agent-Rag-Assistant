using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace RAGKnowledgeAssistant.Helper
{
    public class RelayCommand : ICommand
    {
        private readonly Func<object?, bool>? _canExcute;
        private readonly Action<object?>? _excuteChanged;

        public RelayCommand(Action<object?>? excuteChanged, Func<object?, bool>? canExcute =null)
        {
            _canExcute = canExcute;
            _excuteChanged = excuteChanged;
        }

        public bool CanExecute(object? parameter)=>_canExcute == null|| _canExcute(parameter);

        public void Execute(object? parameter)
        {
           _excuteChanged?.Invoke(parameter);
        }

        public event EventHandler? CanExecuteChanged
        {
            add =>CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }
    }
}
