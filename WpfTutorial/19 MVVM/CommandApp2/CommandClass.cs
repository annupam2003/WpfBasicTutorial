using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CommandApp2;

public class CommandClass : ICommand
{
    Action<object> executeMethod;
    Func<object, bool> canExecuteMethod;

    public event EventHandler? CanExecuteChanged;
    public CommandClass(Action<object> executeMethod, Func<object, bool> canExecuteMethod)
    {
        this.executeMethod = executeMethod;
        this.canExecuteMethod = canExecuteMethod;
    }
    public bool CanExecute(object? parameter) => canExecuteMethod(parameter);
    public void Execute(object? parameter) => executeMethod(parameter);
}
