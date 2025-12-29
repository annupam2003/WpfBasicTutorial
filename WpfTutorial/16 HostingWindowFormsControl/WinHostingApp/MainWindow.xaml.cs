using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms.Integration;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace WinHostingApp;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        var host = new WindowsFormsHost();
        var btn = new System.Windows.Forms.Button { Text = "Click Me Initalization" };
        host.Child = btn;
        hostFrm.Children.Add(host);
    }

    private void Button_Click(object sender, EventArgs e)
    {
        System.Windows.Forms.MessageBox.Show("Windows Button Clicked");
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        var host = new WindowsFormsHost();

        var panel = new System.Windows.Forms.Panel { 
            Dock=System.Windows.Forms.DockStyle.Fill,
            BackColor=System.Drawing.Color.Green,
            Width=500
        };

        var lbl = new System.Windows.Forms.Label()
        {
            Text = "Enter the Name",
            BackColor = System.Drawing.Color.LightPink,
            Top = 10,
            Left = 10
        };

        var txt = new System.Windows.Forms.TextBox()
        {      
            BackColor = System.Drawing.Color.Yellow,
            Top = 10,
            Left = 120
        };

        var btn = new System.Windows.Forms.Button 
        { 
            Text = "Click Me Loading",
            Top=10,
            Left=300,
        };
        btn.Click += (s,e)=> {
            System.Windows.Forms.MessageBox.Show($"Hello {txt.Text}");
        };

        panel.Controls.Add(lbl);
        panel.Controls.Add(btn);
        panel.Controls.Add(txt);

        host.Child = panel;
        hostFrm.Children.Add(host);


    }

   
}