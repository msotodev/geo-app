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
		public partial ObservableCollection<Pin> Pins { get; set; } = [];

		[ObservableProperty]
		public partial Pin? Current { get; set; }

		private string? _defaultPinSvgCache;

		private async Task<string> GetDefaultPinSvgAsync()
		{
			_defaultPinSvgCache ??= await GetContentAsync("pins/current_location.svg");
			
			return _defaultPinSvgCache;
		}

		[RelayCommand]
		private async Task MapLongPressedAsync(Pin? pin)
		{
			if (pin is null) return;

			string svg = await GetDefaultPinSvgAsync();
			pin.FormattedSource = $"svg-content://{svg}";
			pin.Source = svg;
			pin.Label = $"Point {Pins.Count + 1}";
			Pins.Add(pin);
			Current = pin;
		}

		[RelayCommand]
		private async Task AppearingAsync()
		{
			LocationResult result = await location.GetCurrentLocationAsync();

			string currentPinSvg = await GetContentAsync("pins/current_location.svg");

			Current = new Pin
			{
				Latitude = result.Latitude,
				Longitude = result.Longitude,
				FormattedSource = $"svg-content://{currentPinSvg}",
				Source = currentPinSvg,
			};

			Pin[] pins = await Task.WhenAll(
				Enumerable.Range(0, 50).Select(
					x => GetRandomPinAsync(
						$"Point {x + 1}", 20.6000, 20.7600, -103.4600, -103.2500
					)
				)
			);

			Pins = new ObservableCollection<Pin>(pins);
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
				Label = $"Point {Pins.Count + 1}"
			};

			Pins.Add(pin);
		}

		[RelayCommand]
		private async Task PinTappedAsync(Pin? pin)
		{
			Current = pin;
		}

		private static async Task<string> GetContentAsync(string filename)
		{
			Stream stream = await FileSystem.OpenAppPackageFileAsync(filename);

			string text = await new StreamReader(stream).ReadToEndAsync();

			return text;
		}

		public static async Task<Pin> GetRandomPinAsync(
			string label,
			double minLatitude,
			double maxLatitude,
			double minLongitude,
			double maxLongitude
		)
		{
			double latitude = minLatitude + (Random.Shared.NextDouble() * (maxLatitude - minLatitude));
			double longitude = minLongitude + (Random.Shared.NextDouble() * (maxLongitude - minLongitude));

			int booleanValue = Random.Shared.Next(0, 2);
			string pinType = booleanValue == 0 ? "traffic_agent" : "traffic_violation";
			string svgContent = await GetContentAsync($"pins/{pinType}.svg");

			return new Pin
			{
				Latitude = latitude,
				Longitude = longitude,
				Label = label,
				FormattedSource = $"svg-content://{svgContent}",
				Source = svgContent,
				Tag = Capitalize(pinType.Replace("_", " "))
			};
		}

		private static string Capitalize(
			string capital
		) => char.ToUpper(capital[0]) + capital[1..];
	}
}
