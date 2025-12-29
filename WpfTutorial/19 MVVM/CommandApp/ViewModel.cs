using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace CommandApp;

public class ViewModel
{
    public ICommand MyCommand { get; set; }
    public ViewModel() => MyCommand = new CommandClass(ExecuteMethod, canExecuteMethod);
    private bool canExecuteMethod(object? parameter) => true;
    private void ExecuteMethod(object? parameter) => MessageBox.Show("Command executed on Code Behind");
}
