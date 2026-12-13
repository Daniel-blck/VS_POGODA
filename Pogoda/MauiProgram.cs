using Microsoft.Extensions.Logging;
using Pogoda.Services;
using Pogoda.ViewModels;

namespace Pogoda;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddSingleton<PogodaSerwis>();
		builder.Services.AddSingleton<PowietrzeSerwis>();
		builder.Services.AddTransient<PogodaViewModel>();
		builder.Services.AddTransient<MainPage>();
		builder.Services.AddTransient<ZnaczenieViewModel>();
		builder.Services.AddTransient<ZnaczeniePage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
