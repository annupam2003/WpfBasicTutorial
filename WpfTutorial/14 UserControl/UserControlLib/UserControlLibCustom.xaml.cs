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
/// Interaction logic for UserControlLibCustom.xaml
/// </summary>
public partial class UserControlLibCustom : UserControl
{
    public UserControlLibCustom()
    {
        InitializeComponent();
    }

    private void btn_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(txt.Text);
    }

}
