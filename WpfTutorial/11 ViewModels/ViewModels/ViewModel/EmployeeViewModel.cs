using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModels.Model;

namespace ViewModels.ViewModel;

public class EmployeeViewModel
{
    public Employee employee { get; set; }
    public EmployeeViewModel()
    {
        employee = new Employee()
        {
            EmployeeId = 1,
            Name = "Deep",
            Department = "Account",
            Address = "New Delhi"
        };
    }
}
