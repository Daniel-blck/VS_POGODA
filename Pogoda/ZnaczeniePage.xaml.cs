using Pogoda.ViewModels;

namespace Pogoda;

public partial class ZnaczeniePage : ContentPage
{
	public ZnaczeniePage(ZnaczenieViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}
