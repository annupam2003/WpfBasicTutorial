using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UserControlLib;

/// <summary>
/// Interaction logic for UserControlGetSet.xaml
/// </summary>
public partial class UserControlGetSet : UserControl
{
    public UserControlGetSet()
    {
        InitializeComponent();
    }

    public string lblContent
    {
        get { return lbl.Content.ToString(); }
        set { lbl.Content = value; }
    }
    public string txtText
    {
        get { return txt.Text.ToString(); }
        set { txt.Text = value; }
    }
    public ImageSource imgSource
    {
        get { return Img.Source; }
        set { Img.Source = value; }
    }

}
