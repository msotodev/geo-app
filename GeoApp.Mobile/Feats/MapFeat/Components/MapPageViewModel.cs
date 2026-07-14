using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GeoApp.Mobile.Services.Location;
using GeoApp.Mobile.Services.Maps;

namespace GeoApp.Mobile.Feats.MapFeat.Components
{
	public partial class MapPageViewModel : ObservableObject
	{
		private readonly IMapService _mapService;

		private readonly ILocationService _locationService;

		[ObservableProperty]
		public partial bool IsLocationBusy { get; set; }

		[ObservableProperty]
		public partial string? StatusMessage { get; set; }

		public MapPageViewModel(
			IMapService mapService, ILocationService locationService
		)
		{
			_mapService = mapService;
			_locationService = locationService;

			InitializeMap();
		}

		public IMapService MapService => _mapService;

		[RelayCommand]
		private async Task CenterOnMyLocationAsync()
		{
			if (IsLocationBusy) return;

			IsLocationBusy = true;
			StatusMessage = null;

			try
			{
				LocationResult result = await _locationService.GetCurrentLocationAsync();

				if (result.Success && result.Latitude.HasValue && result.Longitude.HasValue)
				{
					_mapService.CenterOn(
						result.Longitude.Value, result.Latitude.Value
					);

					StatusMessage = null;
				}
				else
				{
					StatusMessage = result.ErrorMessage;
				}
			}
			finally
			{
				IsLocationBusy = false;
			}
		}

		private void InitializeMap()
		{
			_mapService.InitializeMap(centerX: -99.1332, centerY: 19.4326, zoomLevel: 10);
		}
	}
}
