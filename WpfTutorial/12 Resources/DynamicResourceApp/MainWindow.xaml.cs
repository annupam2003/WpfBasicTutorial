using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;
using Application = System.Windows.Application;

namespace DynamicResourceApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LightTheme_Click(object sender, RoutedEventArgs e)
        {
            ApplyTheme("LightTheme");
            ApplyImage("LightImage");
        }

        private void DarkTheme_Click(object sender, RoutedEventArgs e)
        {
            ApplyTheme("DarkTheme");
            ApplyImage("DarkImage");
        }

        private void ApplyTheme(string theams)
        {
            var theme = new ResourceDictionary
            {
                Source = new Uri($"Resources/Themes/{theams}.xaml", UriKind.Relative)
            };
            //Application.Current.Resources.MergedDictionaries.Clear();
            //Application.Current.Resources.MergedDictionaries.Add(theme);

            // Find old image dictionary

            var appResources = Application.Current.Resources.MergedDictionaries;
            var oldDict = appResources.FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("Theme"));

            if (oldDict != null)
                appResources.Remove(oldDict);
            appResources.Add(theme);
        }
        private void ApplyImage(string Images)
        {
            var img = new ResourceDictionary
            {
                Source = new Uri($"Resources/Img/{Images}.xaml", UriKind.Relative)
            };


            // Find old image dictionary
            var appResources = Application.Current.Resources.MergedDictionaries;
            var oldDict = appResources .FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("Image"));

            if (oldDict != null)
                appResources.Remove(oldDict);
            appResources.Add(img);
        }
    }
}