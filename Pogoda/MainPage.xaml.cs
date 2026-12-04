using Pogoda.ViewModels;

namespace Pogoda;

public partial class MainPage : ContentPage
{
	private readonly PogodaViewModel _vm;

	public MainPage(PogodaViewModel vm)
	{
		InitializeComponent();
		BindingContext = _vm = vm;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _vm.OdswiezCommand.ExecuteAsync(null);
	}
}
