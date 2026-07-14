using Mapsui;
using Mapsui.Layers;
using Mapsui.Projections;
using Mapsui.Tiling;
using Map = Mapsui.Map;

namespace GeoApp.Mobile.Services.Maps
{
    public class MapService : IMapService
    {
        private const double ZOOM_LEVEL_0_RESOLUTION = 156543.03392;

        private readonly Map _map;

        public MapService()
        {
            _map = new Map();
        }

        public Map GetMap()
        {
            return _map;
        }

        public void InitializeMap(double centerX, double centerY, double zoomLevel)
        {
            _map.Layers.Clear();
            _map.Layers.Add(OpenStreetMap.CreateTileLayer());

            (double x, double y) = SphericalMercator.FromLonLat(centerX, centerY);
            double resolution = ResolutionFromZoomLevel(zoomLevel);

            _map.Navigator?.CenterOnAndZoomTo(new MPoint(x, y), resolution);
        }

        public void AddLayer(ILayer layer)
        {
            _map.Layers.Add(layer);
        }

        public void CenterOn(double longitude, double latitude)
        {
            (double x, double y) = SphericalMercator.FromLonLat(longitude, latitude);

            _map.Navigator?.CenterOn(x, y);
        }

        public void RemoveLayer(string layerName)
        {
            ILayer? layerToRemove = null;

            foreach (ILayer layer in _map.Layers)
            {
                if (layer.Name == layerName)
                {
                    layerToRemove = layer;

                    break;
                }
            }

            if (layerToRemove is not null)
            {
                _map.Layers.Remove(layerToRemove);
            }
        }

        private static double ResolutionFromZoomLevel(double zoomLevel)
        {
            return ZOOM_LEVEL_0_RESOLUTION / Math.Pow(2, zoomLevel);
        }
    }
}
