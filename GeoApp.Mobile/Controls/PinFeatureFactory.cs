using Mapsui;
using Mapsui.Layers;
using Mapsui.Projections;
using Mapsui.Styles;
using System.Diagnostics;

namespace GeoApp.Mobile.Controls
{
	public static class PinFeatureFactory
	{
		public static PointFeature Create(Pin pin)
		{
			(double x, double y) = SphericalMercator.FromLonLat(pin.Longitude, pin.Latitude);

			PointFeature feature = new(new MPoint(x, y));

			Debug.WriteLine("PinFeatureFactory: ", pin.FormattedSource);

			feature.Styles =
			[
				new ImageStyle
				{
					Image = pin.FormattedSource,
					SymbolScale = pin.Scale,
					SymbolRotation = pin.RotationDegrees,
					RotateWithMap = false
				}
			];

			feature["Id"] = pin.Id;
			feature["Label"] = pin.Label;
			feature["Pin"] = pin;

			return feature;
		}
	}
}
