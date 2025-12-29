using CurdProj.AdoNet;
using CurdProj.Command;
using CurdProj.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace CurdProj.ViewModels;

public class MainWindowViewModel : INotifyPropertyChanged
{
    AdoDbContext context;
    public RelayCommand MyCommand { get; set; }

    private ObservableCollection<Employee> _employees;
    public ObservableCollection<Employee> EmployeesList
    {
        get { return _employees; }
        set { _employees = value; OnPropertyChanged(nameof(EmployeesList)); }
    }

    private Employee _currentEmployee;
    public Employee CurrentEmployee
    {
        get { return _currentEmployee; }
        set { _currentEmployee = value; OnPropertyChanged(nameof(CurrentEmployee)); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public void OnPropertyChanged(string? PropertyName)
    {
        if (PropertyChanged != null)
            PropertyChanged(this, new PropertyChangedEventArgs(PropertyName));
    }
   

    public MainWindowViewModel()
    {
        MyCommand = new RelayCommand(Execute);
        context = new AdoDbContext();
        CurrentEmployee = new Employee();
        LoadAllEmployee();
    }

    public void Execute(object parameter)
    {
        string param = parameter as string;
        if (param != null)
        {
            if (CurrentEmployee.Id == 0 && param != "Clear")
            {
                MessageBox.Show("No record found");
                return;
            }
            switch (param)
            {
                case "Add":
                    context.AddEmployee(CurrentEmployee);
                    break;
                case "Edit":
                    context.EditEmployee(CurrentEmployee);
                    break;
                case "Delete":
                    context.DelEmployee(CurrentEmployee);
                    break;
                case "Clear":
                    ClearEmployee();
                    break;
            }
            LoadAllEmployee();
            ClearEmployee();
        }
        else
        {
            MessageBox.Show("No Input command found");
        }

    }

    void LoadAllEmployee() => EmployeesList = new ObservableCollection<Employee>(context.GetAllEmployee());
    void ClearEmployee() => CurrentEmployee = new Employee();
}
