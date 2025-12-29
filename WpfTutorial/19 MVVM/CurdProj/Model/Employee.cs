using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurdProj.Model;

public class Employee : INotifyPropertyChanged
{
    private int _id;
    private string _name;
    private string _address;
    private string _city;
    private double _salary;

    public int Id
    {
        get { return _id; }
        set { _id = value; OnPropertyChanged(nameof(Id)); }
    }
    public string Name
    {
        get { return _name; }
        set { _name = value; OnPropertyChanged(nameof(Name)); }
    }
    public string Address
    {
        get { return _address; }
        set { _address = value; OnPropertyChanged(nameof(Address)); }
    }
    public string City
    {
        get { return _city; }
        set { _city = value; OnPropertyChanged(nameof(City)); }
    }
    public double Salary
    {
        get { return _salary; }
        set { _salary = value; OnPropertyChanged(nameof(Salary)); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public void OnPropertyChanged(string? PropertyName)
    {
        if (PropertyChanged != null)
            PropertyChanged(this, new PropertyChangedEventArgs(PropertyName));
    }
}
