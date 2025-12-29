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
using System.Windows.Shapes;
using System.Speech.Synthesis;

namespace WpfApp_Controls
{
    /// <summary>
    /// Interaction logic for SpeechExp.xaml
    /// </summary>
    public partial class SpeechExp : Window
    {
        public SpeechExp()
        {
            InitializeComponent();
        }

        private void btn_Click(object sender, RoutedEventArgs e)
        {
            if(!string.IsNullOrWhiteSpace(txt.Text))
            {
                SpeechSynthesizer syn = new SpeechSynthesizer();
                syn.Speak(txt.Text);
            }
        }
    }
}
