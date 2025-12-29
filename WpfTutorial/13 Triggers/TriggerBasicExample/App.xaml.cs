using System.Configuration;
using System.Data;
using System.Windows;

namespace TriggerBasicExample;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    Window window = null;
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        int index = 2;
        switch (index)
        {
            case 1:
                window = new ControlTemplateTriggerExample();
                break;
            case 2:
                window = new TriggerThemeSwitchExample();
                break;
                
            default:
                window = new MainWindow();  
                break;
        }
        if (window != null)
        {
            window.Show();
        }
    }
}
