using GeoApp.Mobile.Feats.MapFeat.Components;
using Mapsui.UI.Maui;

namespace GeoApp.Mobile.Feats.Map.Components
{
    public partial class MapPage : ContentPage
    {
        private readonly MapPageViewModel _viewModel;

        public MapPage(MapPageViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;

            MapCtrl.Map = _viewModel.MapService.GetMap();
        }
    }
}
