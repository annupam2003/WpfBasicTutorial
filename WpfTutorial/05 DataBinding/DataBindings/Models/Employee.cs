using System;
using System.Collections.Generic;
using System.Text;

namespace DataBindings.Models;

public class Employee
{
    public int EmpId { get; set; } = 0;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}
