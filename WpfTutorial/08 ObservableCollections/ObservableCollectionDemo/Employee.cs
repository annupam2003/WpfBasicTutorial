using System.ComponentModel;
using System.Windows.Controls;

namespace ObservableCollectionDemo;

public class Employee
{
    public int EmpId { get; set; } = 0;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}

//public class Employee
//{
//    private int empId;

//    public int EmpId
//    {
//        get => empId;
//        set
//        {
//            if (empId != value)
//            {
//                empId = value;
//                OnPropertyChanged(nameof(EmpId));
//            }
//        }
//    }

//    private string firstname;

//    public string FirstName
//    {
//        get => firstname;
//        set
//        {
//            if (firstname != value)
//            {
//                firstname = value;
//                OnPropertyChanged(nameof(FirstName));
//            }
//        }
//    }

//    private string lastName;

//    public string LastName
//    {
//        get => lastName;
//        set
//        {
//            if (lastName != value)
//            {
//                lastName = value;
//                OnPropertyChanged(nameof(LastName));
//            }
//        }
//    }

//    private string address;

//    public string Address
//    {
//        get => address;
//        set
//        {
//            if (address != value)
//            {
//                address = value;
//                OnPropertyChanged(nameof(Address));
//            }
//        }
//    }
//    private string city;

//    public string City
//    {
//        get => city;
//        set
//        {
//            if (city != value)
//            {
//                city = value;
//                OnPropertyChanged(nameof(City));
//            }
//        }
//    }

//    public event PropertyChangedEventHandler? PropertyChanged;
//    protected void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));



//}