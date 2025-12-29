using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace CommandApp2;

public class ViewModel
{
    public ICommand MyCommand { get; set; }
    public ViewModel() => MyCommand = new CommandClass(ExecuteMethod, canExecuteMethod);
    private bool canExecuteMethod(object? parameter) => true;
    private void ExecuteMethod(object? parameter) =>  MessageBox.Show($"You are clicking {parameter.ToString()} Button", parameter.ToString());
    
}
