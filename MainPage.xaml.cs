using Microsoft.Extensions.DependencyInjection;
using ITEC634WeatherApp.ViewModels;

namespace ITEC634WeatherApp;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();
		BindingContext = App.Services?.GetService<MainViewModel>();
	}
}
