using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ViewModels.ViewModel;

namespace ViewModels;

/// <summary>
/// Interaction logic for ViewModeDataBinding.xaml
/// </summary>
public partial class ViewModeDataBinding : Window
{
    public EmployeeViewModel EmpVM { get; set; }
    public ViewModeDataBinding()
    {
        InitializeComponent();
        EmpVM = new EmployeeViewModel();
        this.DataContext = EmpVM.employee;
    }
}
