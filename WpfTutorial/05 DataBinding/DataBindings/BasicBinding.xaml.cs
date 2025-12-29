using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DataBindings
{
    /// <summary>
    /// Interaction logic for BasicBinding.xaml
    /// </summary>
    public partial class BasicBinding : Window
    {
        public BasicBinding()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //OneTime Binding Set
            slider.Value = 50;
            txtOneTime.Text=slider.Value.ToString();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Button clicked");
            btn1.IsEnabled = !btn1.IsEnabled;
        }
    }
}
