using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace PropertyChangeNotify;

public class Person : INotifyPropertyChanged
{
    private string _firstName;
    private string _lastName;
    private string _fullName;

    public string FirstName
    {
        get { return _firstName; }
        set { _firstName = value;
            OnPropertyChanges("FullName");
        }
    }
    public string LastName
    {
        get { return _lastName; }
        set { _lastName = value;
            OnPropertyChanges("FullName");
        }
    }
    public string FullName
    {
        get { return $"{FirstName} {LastName}";  }
        set { _fullName = value; }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public void OnPropertyChanges(string PropCng)
    {
        if(PropertyChanged != null)
        {
            this.PropertyChanged(this, new PropertyChangedEventArgs(PropCng));
        }
    }


}
