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

namespace BubblingEventApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int counter=0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Btn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Button clicked");
            counter=1;
            count.Text = counter.ToString();
        }

        private void StackPanel_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("StackPanel clicked");
            counter++;
            count.Text = counter.ToString();
        }

        private void Window_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Windows clicked");
            counter++;
            count.Text = counter.ToString();
        }

        private void BtnStop_Click(object sender, RoutedEventArgs e)
        {
            counter=1;
            MessageBox.Show("Button clicked");
            count.Text = counter.ToString();
            e.Handled = true;
           
        }
    }
}