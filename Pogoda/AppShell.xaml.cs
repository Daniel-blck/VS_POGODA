namespace Pogoda;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();
		Routing.RegisterRoute(nameof(ZnaczeniePage), typeof(ZnaczeniePage));
	}
}
