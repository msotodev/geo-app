namespace GeoApp.Mobile.Feats.ClaudeMap
{
	public partial class MapPage : ContentPage
	{
		private readonly MapPageViewModel ViewModel;

		public MapPage(MapPageViewModel viewModel)
		{
			InitializeComponent();

			BindingContext = ViewModel = viewModel;
		}

		protected override void OnAppearing()
		{
			base.OnAppearing();

			ViewModel.AppearingCommand.ExecuteAsync(this);
		}
	}
}