using System.Configuration;
using System.Data;
using System.Net.Http.Headers;
using System.Windows;

namespace DataTempletes;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    Window window;
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        int i = 2;
        switch (i)
        {
            case 1 :
                window = new Defaults();
                break;
            case 2:
                window = new DataTempletesExp();
                break;
                
            default:
                window = new MainWindow();
                break;
        }
        if (!(window is null))
        {
            window.ShowDialog();
        }
    }
}
