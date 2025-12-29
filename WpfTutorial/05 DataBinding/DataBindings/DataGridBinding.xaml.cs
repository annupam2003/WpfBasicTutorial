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
/// Interaction logic for DataGridBinding.xaml
/// </summary>
public partial class DataGridBinding : Window
{

    public DataGridBinding()
    {
        InitializeComponent();
        Dgrid.ItemsSource = GetData();
    }
    List<Employee> GetData()
    {
        return new List<Employee>(){
            new Employee() { EmpId = 1, FirstName = "auk1", LastName = "Kum1", Address = "mayur1", City = "Delhi1" },
            new Employee() { EmpId = 2, FirstName = "auk2", LastName = "Kum2", Address = "mayur2", City = "Delhi2" },
            new Employee() { EmpId = 3, FirstName = "auk3", LastName = "Kum3", Address = "mayur2", City = "Delhi3" },
            new Employee() { EmpId = 4, FirstName = "auk4", LastName = "Kum4", Address = "mayur3", City = "Delhi4" },
            new Employee() { EmpId = 5, FirstName = "auk5", LastName = "Kum5", Address = "mayur5", City = "Delhi5" },
            new Employee() { EmpId = 6, FirstName = "auk6", LastName = "Kum6", Address = "mayur6", City = "Delhi6" },
            new Employee() { EmpId = 7, FirstName = "auk7", LastName = "Kum7", Address = "mayur7", City = "Delhi7" },
            new Employee() { EmpId = 8, FirstName = "auk8", LastName = "Kum8", Address = "mayur8", City = "Delhi8" },
        };
    }
}
