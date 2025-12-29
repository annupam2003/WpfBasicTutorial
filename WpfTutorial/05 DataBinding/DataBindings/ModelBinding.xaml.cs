using DataBindings.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DataBindings;

/// <summary>
/// Interaction logic for ModelBinding.xaml
/// </summary>
public partial class ModelBinding : Window
{
    Employee employee1,Employee2, Employee3;
    public List<Employee> Employees { get; set; } = new List<Employee>();
    public ModelBinding()
    {
        InitializeComponent();

        employee1 = new Employee
        {
            EmpId = 1,
            FirstName = "Auk",
            LastName = "KUM",
            Address = "95 Laxmi By Nagar",
            City = "New Delhi"
        };
        Employees.Add(employee1);
        this.DataContext = employee1;

        Employee2 = new Employee
        {
            EmpId = 2,
            FirstName = "Kum",
            LastName = "Sng",
            Address = "95 Read Fort",
            City = "New Delhi"
        };
        Employees.Add(Employee2);
        Grd.DataContext = Employee2;

        Employee3 = new Employee
        {
            EmpId = 3,
            FirstName = "Kum",
            LastName = "Sng",
            Address = "95 Moti bag",
            City = "New Delhi"
        };
        Employees.Add(Employee3);
        lst.ItemsSource = Employees;
    }
}
