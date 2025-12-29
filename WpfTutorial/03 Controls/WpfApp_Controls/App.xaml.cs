using System.Configuration;
using System.Data;
using System.Windows;

namespace WpfApp_Controls;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    Window window;
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        int index = 3;
        switch (index) { 
        
            case 0:
                window = new ExpenderExp();
                break;
            case 1:
                window = new FrameExp();
                break;
            case 2:
                window = new GroupBoxExp();
                break;
            case 3:
                window = new SpeechExp();
                break;
            default:
                window = new BorderExp();
                break;
        }
        if (window != null) { 
            window.Show();
        }
    }
}
