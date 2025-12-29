Packaget 

using System.Windows.Forms;
using System.Windows.Forms.Integration;



  <PropertyGroup>
	  <UseWindowsForms>true</UseWindowsForms>
  </PropertyGroup>


  <Window x:Class="Demo.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:wfi="clr-namespace:System.Windows.Forms.Integration;assembly=WindowsFormsIntegration"
        xmlns:wf="clr-namespace:System.Windows.Forms;assembly=System.Windows.Forms">
    <Grid>
        <wfi:WindowsFormsHost>
            <wf:Button Text="WinForms Button" />
        </wfi:WindowsFormsHost>
    </Grid>
</Window>
