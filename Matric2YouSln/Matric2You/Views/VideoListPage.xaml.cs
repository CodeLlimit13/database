using Matric2You.Models;
using Matric2You.ViewModels;

namespace Matric2You.Views
{
    public partial class VideoListPage : ContentPage
    {
        private readonly VideoListViewModel _viewModel;

        public VideoListPage(VideoListViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadVideos();
        }

        private async void OnVideoSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Videos video)
            {
                // Navigate to video player page
                await Navigation.PushAsync(new VideoPlayerPage(video));

                // Deselect the item
                ((CollectionView)sender).SelectedItem = null;
            }
        }
    }
}