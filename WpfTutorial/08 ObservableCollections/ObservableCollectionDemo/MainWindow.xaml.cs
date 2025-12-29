using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ObservableCollectionDemo;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    ObservableCollection<Employee> employee = new ObservableCollection<Employee>();
    public MainWindow()
    {
        InitializeComponent();
        GetData();
        empData.ItemsSource = employee;
    }

    void GetData()
    {

        employee.Add(new Employee() { EmpId = 1, FirstName = "auk1", LastName = "Kum1", Address = "mayur1", City = "Delhi1" });
        employee.Add(new Employee() { EmpId = 2, FirstName = "auk2", LastName = "Kum2", Address = "mayur2", City = "Delhi2" });
        employee.Add(new Employee() { EmpId = 3, FirstName = "auk3", LastName = "Kum3", Address = "mayur2", City = "Delhi3" });
        employee.Add(new Employee() { EmpId = 4, FirstName = "auk4", LastName = "Kum4", Address = "mayur3", City = "Delhi4" });
        employee.Add(new Employee() { EmpId = 5, FirstName = "auk5", LastName = "Kum5", Address = "mayur5", City = "Delhi5" });
        employee.Add(new Employee() { EmpId = 6, FirstName = "auk6", LastName = "Kum6", Address = "mayur6", City = "Delhi6" });
        employee.Add(new Employee() { EmpId = 6, FirstName = "auk6", LastName = "Kum6", Address = "mayur6", City = "Delhi6" });
        employee.Add(new Employee() { EmpId = 8, FirstName = "auk8", LastName = "Kum8", Address = "mayur8", City = "Delhi8" });
    }

    private void btnAdd_Click(object sender, RoutedEventArgs e)
    {
        Employee emp = new Employee()
        {
            EmpId = int.Parse(txtId.Text),
            FirstName = txtFname.Text,
            LastName = txtLname.Text,
            Address = txtAddress.Text,
            City = txtCity.Text,
        };
        if (employee.Any(x => x.EmpId == int.Parse(txtId.Text)))
        {
            MessageBox.Show("Emp Id is already exists !");
        }
        else
        {
            employee.Add(emp);
        }

    }

    private void btnEdt_Click(object sender, RoutedEventArgs e)
    {
        Employee emp = new Employee()
        {
            EmpId = int.Parse(txtId.Text),
            FirstName = txtFname.Text,
            LastName = txtLname.Text,
            Address = txtAddress.Text,
            City = txtCity.Text,
        };

        Employee result = employee.FirstOrDefault(x => x.EmpId == int.Parse(txtId.Text));
        if (result != null)
        {
            employee.Remove(result);
            result.FirstName = txtFname.Text;
            result.LastName = txtLname.Text;
            result.Address = txtAddress.Text;
            result.City = txtCity.Text;
            employee.Add(result);
        }
        else
        {
            MessageBox.Show("Emp Id is not exists !");
        }

    }

    private void btnDel_Click(object sender, RoutedEventArgs e)
    {
        var emp = employee.FirstOrDefault(x => x.EmpId == int.Parse(txtId.Text));
        if (emp != null)
        {
            employee.Remove(emp);
        }
        else
        {
            MessageBox.Show("Emp Id is not exists !");
        }
    }
}
