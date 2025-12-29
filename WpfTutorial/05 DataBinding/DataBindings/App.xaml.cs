using System.Configuration;
using System.Data;
using System.Windows;

namespace DataBindings;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        Window window = null;
        int i = 8;
        switch (i)
        {
            case 1:
                window = new BasicBinding();
                break;
            case 2:
                window = new ModelBinding();
                break;
            case 3:
                window = new DataGridBinding();
                break;
            case 4:
                window = new ComboBoxBinding();
                break;
            case 5:
                window = new XmlDataBinding();  /*DataGrid Biniding*/
                break;
            case 6:
                window = new TreeViewXmlBinding();
                break;
            case 7:
                window = new ListBoxXmlBinding();
                break;
            case 8:
                window = new ListViewXmlBinding();
                break;
                
            default:
                window = new BasicBinding();
                break;

        }
        if (window != null)
        {
            window.Show();
        }
    }
}
