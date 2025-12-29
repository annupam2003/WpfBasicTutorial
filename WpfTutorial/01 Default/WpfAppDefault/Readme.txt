Default application have by default three file
1.App.xaml (app.xaml.cs)
2.Assemblyinfo.cs
3.MainWindow.xaml (MainWindow.xaml.cs)

App file is the startup of applicaion in WPF. Two way you can handle
	1.StartupUri="MainWindow.xaml"	(App.xaml)
	2.Startup="Application_Startup"	(App.xaml)
		2.a event ->void Application_Startup(object sender, StartupEventArgs e) (App.xaml.cs)
			
