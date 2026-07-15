using CommunityToolkit.Mvvm.ComponentModel;

namespace GeoApp.Mobile.Controls
{
	/// <summary>
	/// Domain model representing a point to be rendered on the CustomMap.
	/// Inherits ObservableObject (CommunityToolkit.Mvvm) so that changes made
	/// from a ViewModel (position updates during a survey, re-labeling, etc.)
	/// can be observed by the control without extra plumbing.
	/// </summary>
	public partial class Pin : ObservableObject
	{
		[ObservableProperty]
		public partial string Id { get; set; } = Guid.NewGuid().ToString();

		[ObservableProperty]
		public partial double Latitude { get; set; }

		[ObservableProperty]
		public partial double Longitude { get; set; }

		[ObservableProperty]
		public partial string Label { get; set; } = string.Empty;

		/// <summary>
		/// Identifies the SVG used to render this pin. By default resolved as a
		/// Raw Asset (Resources/Raw/**) via FileSystem.OpenAppPackageFileAsync.
		/// See PinBitmapCache.OpenSvgStreamAsync for supported source formats
		/// and how to extend them (embedded resource, base64, etc.).
		/// </summary>
		[ObservableProperty]
		public partial string FormattedSource { get; set; } = string.Empty;

		[ObservableProperty]
		public partial string Source { get; set; } = string.Empty;

		[ObservableProperty]
		public partial double Scale { get; set; } = 0.5;

		[ObservableProperty]
		public partial double RotationDegrees { get; set; }

		/// <summary>
		/// Arbitrary payload so the consuming app can round-trip domain data
		/// (a survey point id, an asset id, ...) without subclassing Pin.
		/// </summary>
		[ObservableProperty]
		public partial object? Tag { get; set; }
	}
}
