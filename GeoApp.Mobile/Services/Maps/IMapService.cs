using Mapsui.Layers;
using Map = Mapsui.Map;

namespace GeoApp.Mobile.Services.Maps
{
    public interface IMapService
    {
        Map GetMap();

        void InitializeMap(double centerX, double centerY, double zoomLevel);

        void AddLayer(ILayer layer);

        void RemoveLayer(string layerName);

        void CenterOn(double longitude, double latitude);
    }
}
