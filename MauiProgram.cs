using Microsoft.Extensions.Logging;
using ITEC634WeatherApp.Services;
using ITEC634WeatherApp.ViewModels;

namespace ITEC634WeatherApp;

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

		// Register app services and viewmodels
		builder.Services.AddSingleton<WeatherService>(sp => new WeatherService(new System.Net.Http.HttpClient()));
		builder.Services.AddSingleton<MainViewModel>();

#if DEBUG
	builder.Logging.AddDebug();
#endif

	var mauiApp = builder.Build();
	App.Services = mauiApp.Services;
	return mauiApp;
	}
}
