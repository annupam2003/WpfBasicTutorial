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

namespace DataTempletes;

/// <summary>
/// Interaction logic for Defaults.xaml
/// </summary>
public partial class Defaults : Window
{
    public User user { get; set; }
    public Employee emp { get; set; }
    public Defaults()
    {
        InitializeComponent();
        user = new User { 
            FirstName="Kirsh",
            LastName="Singh",
            Address="New Delhi"
        };
        emp = new Employee
        {
            EmpId = 1,
            FirstName = "auk",
            LastName = "kum",
            Address = "new Delhi",
            City = "delhi"
        };
        this.DataContext = this;
        
    }
}
