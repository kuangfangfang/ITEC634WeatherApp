# ITEC634WeatherApp

Cross-platform .NET MAUI Weather Forecast sample for ITEC634 Lab 6.

Features
- MVVM-based `MainViewModel` for user input and API calls
- `WeatherService` calls OpenWeatherMap and deserializes responses

Prerequisites
- .NET SDK 10.x and MAUI workloads installed (Visual Studio 2022/2023 or dotnet CLI)
- For Android: Android SDK and an AVD (emulator) or physical device

Quick Start

1) Set your OpenWeatherMap API key (temporary for current PowerShell session):

```powershell
$env:OPENWEATHER_API_KEY = "YOUR_KEY"
```

Or persist it for new terminals:

```powershell
setx OPENWEATHER_API_KEY "YOUR_KEY"
```

2) Run on Windows (desktop):

```powershell
# from repository root
dotnet build -t:Run -f net10.0-windows10.0.19041.0
```

3) Run on Android (emulator or device)

- Ensure Android SDK platform for API level 36 is installed. The build target can install missing components:

```powershell
# may require admin and can take several minutes
dotnet build -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\Users\Raccoon\AppData\Local\Android\Sdk" "-p:AcceptAndroidSDKLicenses=true"
```

- Start an emulator (AVD Manager in Android Studio, or CLI):

```powershell
"C:\Users\Raccoon\AppData\Local\Android\Sdk\emulator\emulator.exe" -avd Pixel_10_Pro_XL
```

- Deploy & run to the emulator/device:

```powershell
dotnet build -t:Run -f net10.0-android
```

Troubleshooting
- If you see an error about missing `android.jar` (API level X): install Android platforms with the `InstallAndroidDependencies` target above or via Android Studio's SDK Manager.
- If you see `The Android SDK license agreements were not accepted`: run `sdkmanager --licenses` and accept, or pass `-p:AcceptAndroidSDKLicenses=true` to the install target.
- If you see "disk space insufficient" during SDK installation: free disk space on the drive that contains the Android SDK (or change `AndroidSdkDirectory` to a drive with enough free space), then retry the `InstallAndroidDependencies` command.
- If the emulator does not appear in `adb devices`, ensure the AVD boots in Android Studio or try a cold boot in the AVD Manager.

Security / API key
- The app reads `OPENWEATHER_API_KEY` (environment variable) or the Preferences key `OpenWeatherApiKey`.
- For production, prefer `SecureStorage` to store secrets. Example:

```csharp
await SecureStorage.SetAsync("OpenWeatherApiKey", "YOUR_KEY");
var key = await SecureStorage.GetAsync("OpenWeatherApiKey");
```

Project layout (key files)
- `MainPage.xaml`, `MainPage.xaml.cs` — UI and page wiring
- `ViewModels/MainViewModel.cs` — MVVM logic and `SearchCommand`
- `Services/WeatherService.cs` — OpenWeatherMap HTTP client
- `Models/OpenWeatherResponse.cs` — JSON response models

Notes on what I tried here
- Started the AVD `Pixel_10_Pro_XL` but the emulator did not register as an Android device (no entries in `adb devices`).
- Attempted to install Android Platform 36 via the build target, but installation failed with a "disk space insufficient" error while extracting `android.jar`. You must free disk space or install SDK components on a drive with enough space before Android deployment will succeed.

Next actions I can take for you
- Continue and retry Android SDK installation once you free disk space (I can re-run the install here).  
- Implement `SecureStorage` usage in the app and a small UI for entering the API key.  
- Help create an AVD via CLI or show step-by-step screenshots for Android Studio.
