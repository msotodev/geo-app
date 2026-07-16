using Mapsui;
using Mapsui.Extensions;
using Mapsui.Layers;
using Mapsui.Manipulations;
using Mapsui.Projections;
using Mapsui.Tiling;
using Mapsui.UI.Maui;
using Mapsui.Widgets;
using Mapsui.Widgets.InfoWidgets;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Windows.Input;

namespace GeoApp.Mobile.Controls
{
	public class CustomMap : ContentView
	{
		private readonly MapView _mapView;

		private readonly MemoryLayer _pinsLayer;

		private readonly MemoryLayer _currentPinLayer;

		// Guards against overlapping rebuilds when Source changes rapidly
		// (e.g. a live stream of GPS readings during a survey).
		private CancellationTokenSource? _pinsRebuildCts;

		private CancellationTokenSource? _viewportCts;

		public CustomMap()
		{
			LoggingWidget.ShowLoggingInMap = ActiveMode.No;

			_pinsLayer = new() { Name = "PinsLayer", Style = null };
			_currentPinLayer = new() { Name = "CurrentPinLayer", Style = null };
			_mapView = new MapView();
			_mapView.Map.Layers.Add(OpenStreetMap.CreateTileLayer());
			_mapView.Map.Layers.Add(_pinsLayer);
			_mapView.Map.Layers.Add(_currentPinLayer);

			_mapView.MapTapped += OnMapTapped;
			_mapView.Map.Navigator.ViewportChanged += OnViewportChanged;

			Content = _mapView;
		}

		private void OnMapTapped(object? sender, MapEventArgs e)
		{
			if (e.GestureType == GestureType.LongPress)
			{
				(double lon, double lat) = SphericalMercator.ToLonLat(
					e.WorldPosition.X, e.WorldPosition.Y
				);

				Pin pin = new() { Latitude = lat, Longitude = lon };

				if (MapLongPressedCommand?.CanExecute(pin) == true)
					MapLongPressedCommand.Execute(pin);

				return;
			}

			if (e.GestureType != GestureType.SingleTap) return;

			double margin = 40 * _mapView.Map.Navigator.Viewport.Resolution;
			MRect extent = new(
				e.WorldPosition.X - margin, e.WorldPosition.Y - margin,
				e.WorldPosition.X + margin, e.WorldPosition.Y + margin
			);

			double resolution = _mapView.Map.Navigator.Viewport.Resolution;

			List<IFeature> features = [.. _pinsLayer
				.GetFeatures(extent, resolution)
				.Concat(_currentPinLayer.GetFeatures(extent, resolution))];

			if (features.Count == 0) return;

			Pin? closest = null;
			double closestDist = double.MaxValue;

			foreach (IFeature feature in features)
			{
				if (feature["Pin"] is not Pin pin) continue;

				(double px, double py) = SphericalMercator.FromLonLat(pin.Longitude, pin.Latitude);
				double dx = px - e.WorldPosition.X;
				double dy = py - e.WorldPosition.Y;
				double dist = dx * dx + dy * dy;

				if (dist < closestDist)
				{
					closestDist = dist;
					closest = pin;
				}
			}

			if (closest is null || PinTappedCommand is null) return;

			if (PinTappedCommand.CanExecute(closest))
				PinTappedCommand.Execute(closest);
		}

		public static readonly BindableProperty SourceProperty = BindableProperty.Create(
			nameof(Source),
			typeof(IList<Pin>),
			typeof(CustomMap),
			propertyChanged: OnSourceChanged
		);

		public IList<Pin> Source
		{
			get => (IList<Pin>)GetValue(SourceProperty);
			set => SetValue(SourceProperty, value);
		}

		public static readonly BindableProperty CurrentProperty = BindableProperty.Create(
			nameof(Current),
			typeof(Pin),
			typeof(CustomMap),
			propertyChanged: OnCurrentChanged
		);

		public Pin? Current
		{
			get => (Pin?)GetValue(CurrentProperty);
			set => SetValue(CurrentProperty, value);
		}

		public static readonly BindableProperty ZoomProperty = BindableProperty.Create(
			nameof(Zoom),
			typeof(double),
			typeof(CustomMap),
			10.0
		);

		public double Zoom
		{
			get => (double)GetValue(ZoomProperty);
			set => SetValue(ZoomProperty, value);
		}

		public static readonly BindableProperty ZoomDurationProperty = BindableProperty.Create(
			nameof(ZoomDuration),
			typeof(int),
			typeof(CustomMap),
			800
		);

		public int ZoomDuration
		{
			get => (int)GetValue(ZoomDurationProperty);
			set => SetValue(ZoomDurationProperty, value);
		}

		public static readonly BindableProperty PinTappedCommandProperty = BindableProperty.Create(
			nameof(PinTappedCommand),
			typeof(ICommand),
			typeof(CustomMap)
		);

		public ICommand PinTappedCommand
		{
			get => (ICommand)GetValue(PinTappedCommandProperty);
			set => SetValue(PinTappedCommandProperty, value);
		}

		public static readonly BindableProperty MapLongPressedCommandProperty = BindableProperty.Create(
			nameof(MapLongPressedCommand),
			typeof(ICommand),
			typeof(CustomMap)
		);

		public ICommand MapLongPressedCommand
		{
			get => (ICommand)GetValue(MapLongPressedCommandProperty);
			set => SetValue(MapLongPressedCommandProperty, value);
		}

		public static readonly BindableProperty ShowViewportLabelProperty = BindableProperty.Create(
			nameof(ShowViewportLabel),
			typeof(bool),
			typeof(CustomMap),
			false,
			propertyChanged: OnShowViewportLabelChanged
		);

		public bool ShowViewportLabel
		{
			get => (bool)GetValue(ShowViewportLabelProperty);
			set => SetValue(ShowViewportLabelProperty, value);
		}

		public static readonly BindableProperty ViewportLabelTextProperty = BindableProperty.Create(
			nameof(ViewportLabelText),
			typeof(string),
			typeof(CustomMap),
			string.Empty
		);

		public string ViewportLabelText
		{
			get => (string)GetValue(ViewportLabelTextProperty);
			set => SetValue(ViewportLabelTextProperty, value);
		}

		private static void OnShowViewportLabelChanged(
			BindableObject bindable, object oldValue, object newValue
		)
		{
			CustomMap control = (CustomMap)bindable;
			if ((bool)newValue)
				control.QueuePinsRebuild();
		}

		private void OnViewportChanged(object? sender, ViewportChangedEventArgs e)
		{
			_viewportCts?.Cancel();
			_viewportCts = new CancellationTokenSource();
			CancellationToken token = _viewportCts.Token;
			_ = DebounceRefreshVisibleAsync(token);
		}

		private async Task DebounceRefreshVisibleAsync(CancellationToken token)
		{
			try
			{
				await Task.Delay(100, token);
				if (!token.IsCancellationRequested)
					QueuePinsRebuild();
			}
			catch (TaskCanceledException) { }
		}

		private static bool IsPinInExtent(Pin pin, MRect extent)
		{
			(double x, double y) = SphericalMercator.FromLonLat(pin.Longitude, pin.Latitude);
			return x >= extent.MinX && x <= extent.MaxX && y >= extent.MinY && y <= extent.MaxY;
		}

		// ---- Source -------------------------------------------------------

		private static void OnSourceChanged(
			BindableObject bindable, object oldValue, object newValue
		)
		{
			CustomMap control = (CustomMap)bindable;

			if (oldValue is INotifyCollectionChanged oldObservable)
				oldObservable.CollectionChanged -= control.OnSourceCollectionChanged;

			if (newValue is INotifyCollectionChanged newObservable)
				newObservable.CollectionChanged += control.OnSourceCollectionChanged;

			control.QueuePinsRebuild();
		}

		private void OnSourceCollectionChanged(
			object? sender, NotifyCollectionChangedEventArgs e
		) => QueuePinsRebuild();

		private void QueuePinsRebuild()
		{
			_pinsRebuildCts?.Cancel();
			CancellationTokenSource cts = new();
			_pinsRebuildCts = cts;
			_ = RebuildPinsLayerAsync(cts.Token);
		}

		private async Task RebuildPinsLayerAsync(CancellationToken token)
		{
			IList<Pin>? source = Source;

			if (source is null)
			{
				_pinsLayer.Features = [];
				_pinsLayer.DataHasChanged();
				return;
			}

			MRect? viewportExtent = _mapView.Map.Navigator.Viewport.ToExtent();

			MRect? filterExtent = viewportExtent is not null
				? new MRect(
					viewportExtent.MinX - viewportExtent.Width * 0.5,
					viewportExtent.MinY - viewportExtent.Height * 0.5,
					viewportExtent.MaxX + viewportExtent.Width * 0.5,
					viewportExtent.MaxY + viewportExtent.Height * 0.5
				)
				: null;

			List<Pin> pins = [.. source];
			List<IFeature> features = new(Math.Min(pins.Count, 200));

			foreach (Pin? pin in pins)
			{
				if (token.IsCancellationRequested)
					return;

				if (string.IsNullOrWhiteSpace(pin.FormattedSource))
					continue;

				if (filterExtent is not null && !IsPinInExtent(pin, filterExtent))
					continue;

				features.Add(PinFeatureFactory.Create(pin));
			}

			if (token.IsCancellationRequested)
				return;

			_pinsLayer.Features = features;

			string text = $"{features.Count}/{pins.Count} features in viewport";
			Debug.WriteLine(text);
			ViewportLabelText = text;

			_pinsLayer.DataHasChanged();
		}

		// ---- Current --------------------------------------------------------

		private static void OnCurrentChanged(
			BindableObject bindable, object oldValue, object newValue
		)
		{
			CustomMap control = (CustomMap)bindable;

			control.RebuildCurrentPinLayer((Pin?)newValue);
		}

		private void RebuildCurrentPinLayer(Pin? current)
		{
			if (current is null || string.IsNullOrWhiteSpace(current.FormattedSource))
			{
				_currentPinLayer.Features = [];
				_currentPinLayer.DataHasChanged();
				return;
			}

			_currentPinLayer.Features =
			[
				PinFeatureFactory.Create(current)
			];

			_currentPinLayer.DataHasChanged();

			_mapView.MyLocationLayer.UpdateMyLocation(
				new Position(current.Latitude, current.Longitude), true
			);

			(double x, double y) = SphericalMercator.FromLonLat(
				current.Longitude, current.Latitude
			);

			_mapView.Map.Navigator.CenterOnAndZoomTo(
				new MPoint(x, y),
				Zoom,
				duration: ZoomDuration,
				easing: new Mapsui.Animations.Easing(t => t * t * (3 - 2 * t))
			);
		}
	}
}
