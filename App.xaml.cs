using Microsoft.Extensions.DependencyInjection;

namespace ITEC634WeatherApp;

public partial class App : Application
{
	public static IServiceProvider? Services { get; set; }

	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}