using System.Configuration;
using System.Data;
using System.Windows;

namespace ViewModels
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        Window window = null;
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            int i = 2;
            switch (i)
            {
                case 1:
                    window = new SimpleDataBinding();
                    break;
                case 2:
                    window = new ViewModeDataBinding();
                    break;
                default:
                    window = new SimpleDataBinding();
                    break;
            }
            if (window != null)
            {
                window.ShowDialog();
            }


        }
    }

}
