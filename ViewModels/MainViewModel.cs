using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ITEC634WeatherApp.Models;
using ITEC634WeatherApp.Services;
using Microsoft.Maui.Storage;

namespace ITEC634WeatherApp.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly WeatherService _weatherService;

    public MainViewModel(WeatherService weatherService)
    {
        _weatherService = weatherService;
        SearchCommand = new Command(async () => await SearchAsync());
    }

    private string _city = string.Empty;
    public string City { get => _city; set => SetProperty(ref _city, value); }

    private string _temperature = "";
    public string Temperature { get => _temperature; set => SetProperty(ref _temperature, value); }

    private string _condition = "";
    public string Condition { get => _condition; set => SetProperty(ref _condition, value); }

    private bool _isBusy;
    public bool IsBusy { get => _isBusy; set => SetProperty(ref _isBusy, value); }

    public ICommand SearchCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    private async Task SearchAsync()
    {
        try
        {
            IsBusy = true;
            Temperature = "—";
            Condition = string.Empty;

            var apiKey = Environment.GetEnvironmentVariable("OPENWEATHER_API_KEY");
            if (string.IsNullOrEmpty(apiKey))
            {
                apiKey = Preferences.Get("OpenWeatherApiKey", string.Empty);
            }

            if (string.IsNullOrEmpty(apiKey))
            {
                await Application.Current.MainPage.DisplayAlert("API Key Missing", "Set OPENWEATHER_API_KEY environment variable or Preferences 'OpenWeatherApiKey'.", "OK");
                return;
            }

            var result = await _weatherService.GetWeatherAsync(City, apiKey);
            if (result == null)
            {
                await Application.Current.MainPage.DisplayAlert("Not found", "Weather not found or API error.", "OK");
                return;
            }

            Temperature = $"{result.Main.Temp} °C";
            Condition = result.Weather?.FirstOrDefault()?.Main ?? result.Weather?.FirstOrDefault()?.Description ?? "";
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "", Action? onChanged = null)
    {
        if (EqualityComparer<T>.Default.Equals(backingStore, value)) return false;
        backingStore = value;
        onChanged?.Invoke();
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}
