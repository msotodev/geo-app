using GeoApp.Mobile.Feats.MapFeat.Components;
using GeoApp.Mobile.Feats.Map.Components;
using GeoApp.Mobile.Services.Location;
using GeoApp.Mobile.Services.Maps;
using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls;
using SkiaSharp.Views.Maui.Handlers;

namespace GeoApp.Mobile
{
	public static class MauiProgram
	{
		public static MauiApp CreateMauiApp()
		{
			MauiAppBuilder builder = MauiApp.CreateBuilder();

			builder.UseMauiApp<App>().ConfigureMauiHandlers(
				handlers =>
				{
					handlers.AddHandler<SKGLView, SKGLViewHandler>();
					handlers.AddHandler<SKCanvasView, SKCanvasViewHandler>();
				}
			).ConfigureFonts(
				fonts =>
				{
					fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
					fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
				}
			);

			builder.Services.AddSingleton<IMapService, MapService>();
			builder.Services.AddSingleton<ILocationService, LocationService>();
			builder.Services.AddTransient<MapPageViewModel>();
			builder.Services.AddTransient<MapPage>();

#if DEBUG
			builder.Logging.AddDebug();
#endif

			return builder.Build();
		}
	}
}
