using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GeoApp.Mobile.Controls;
using GeoApp.Mobile.Services.Location;
using System.Collections.ObjectModel;

namespace GeoApp.Mobile.Feats.ClaudeMap
{
	public partial class MapPageViewModel(
		ILocationService location
	) : ObservableObject
	{
		[ObservableProperty]
		public partial string PinImageSource { get; set; }

		[ObservableProperty]
		public partial ObservableCollection<Pin> Pins { get; set; } = [];

		[ObservableProperty]
		public partial Pin? Current { get; set; }

		[RelayCommand]
		private async Task AppearingAsync()
		{
			LocationResult result = await location.GetCurrentLocationAsync();

			string currentPinSvg = await GetContentAsync("pins/current_location.svg");

			Current = new Pin
			{
				Latitude = result.Latitude,
				Longitude = result.Longitude,
				ImageSource = $"svg-content://{currentPinSvg}",
			};

			PinImageSource = $"svg-content://{currentPinSvg}";

			Pins.Add(
				new Pin
				{
					Latitude = 20.6597,
					Longitude = -103.3496,
					Label = "Site A",
					ImageSource = $"svg-content://{currentPinSvg}",
				}
			);

			string trafficViolation = await GetContentAsync("pins/traffic_violation.svg");

			Pins.Add(
				new Pin
				{
					Latitude = 20.6688,
					Longitude = -103.3481,
					Label = "Guadalajara",
					ImageSource = $"svg-content://{trafficViolation}",
				}
			);

			await Task.CompletedTask;
		}

		/// <summary>
		/// Example of capturing a new geographic point (e.g. from the device's
		/// GNSS reading) and marking it as the active/current pin.
		/// </summary>
		[RelayCommand]
		private void CapturePoint((double Latitude, double Longitude) location)
		{
			Pin pin = new()
			{
				Latitude = location.Latitude,
				Longitude = location.Longitude,
				Label = $"Point {Pins.Count + 1}",
				ImageSource = PinImageSource,
			};

			Pins.Add(pin);
		}

		[RelayCommand]
		private async Task AddPinAsync()
		{
			// Random latitude near Guadalajara
			double latitude = 20 + Random.Shared.NextDouble() * 0.1;
			double longitude = -103 + Random.Shared.NextDouble() * 0.1;

			int booleanValue = Random.Shared.Next(0, 2);
			string pinType = booleanValue == 0 ? "traffic_agent" : "traffic_violation";
			string svgContent = await GetContentAsync($"pins/{pinType}.svg");

			Pins.Add(
				new Pin
				{
					Latitude = latitude,
					Longitude = longitude,
					Label = "Guadalajara",
					ImageSource = $"svg-content://{svgContent}",
				}
			);
		}

		private static async Task<string> GetContentAsync(string filename)
		{
			Stream stream = await FileSystem.OpenAppPackageFileAsync(filename);

			string text = await new StreamReader(stream).ReadToEndAsync();

			return text;
		}
	}
}
