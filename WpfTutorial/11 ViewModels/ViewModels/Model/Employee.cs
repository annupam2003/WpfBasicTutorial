using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModels.Model;

public class Employee
{
    public int EmployeeId { get; set; } = 0;
    public string Name { get; set; }=string.Empty;
    public string Department { get; set; }  = string.Empty;
    public string Address { get; set; } = string.Empty;
}
