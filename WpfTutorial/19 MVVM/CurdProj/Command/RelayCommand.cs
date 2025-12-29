using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Navigation;

namespace CurdProj.Command;

public class RelayCommand : ICommand
{
    public event EventHandler? CanExecuteChanged;

    Action<object> ExecuteMethod;
    public RelayCommand(Action<object> ExecuteMethod) => this.ExecuteMethod = ExecuteMethod;
    public bool CanExecute(object? parameter) => true;
    public void Execute(object? parameter) => ExecuteMethod(parameter);
}
