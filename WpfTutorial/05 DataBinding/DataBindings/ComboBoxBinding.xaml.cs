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
/// Interaction logic for ComboBoxBinding.xaml
/// </summary>
public partial class ComboBoxBinding : Window
{
    public ComboBoxBinding()
    {
        InitializeComponent();
        cBox2.DataContext = GetData();
        cBox1.ItemsSource = GetData();
        Spnl3.DataContext = GetData();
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

    private void cBox2_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var emp = GetData().FirstOrDefault(x=>x.EmpId == Int32.Parse(cBox2.SelectedValue.ToString()));
        MessageBox.Show($" Name of employee : {emp.FirstName} {emp.LastName}");
    }

    private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Spnl4.DataContext = GetData().FirstOrDefault(x => x.EmpId == Int32.Parse(cBox3.SelectedValue.ToString()));
    }
}
