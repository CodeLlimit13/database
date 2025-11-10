using Matric2You.Models;
using Matric2You.Services;
using Matric2You.ViewModels;

namespace Matric2You.Views
{
    public partial class Content : ContentPage
    {
        private readonly VideoService _videoService;
        private readonly AudioService _audioService;

        // Constructor with dependency injection
        public Content(VideoService videoService, AudioService audioService)
        {
            InitializeComponent();
            _videoService = videoService;
            _audioService = audioService;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            try
            {
                await LoadVideos();
                await LoadAudio();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in OnAppearing: {ex.Message}");
            }
        }

        private async Task LoadVideos()
        {
            try
            {
                LoadingIndicator.IsRunning = true;
                LoadingIndicator.IsVisible = true;

                // Load recent videos
                var videos = await _videoService.GetRecentVideos(10);

                VideosCollectionView.ItemsSource = videos;

                System.Diagnostics.Debug.WriteLine($"✅ Loaded {videos.Count} videos");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error loading videos: {ex.Message}");
                // Show user-friendly message only if there's a real error
            }
            finally
            {
                LoadingIndicator.IsRunning = false;
                LoadingIndicator.IsVisible = false;
            }
        }

        private async Task LoadAudio()
        {
            try
            {
                // Load recent audio files
                var audioFiles = await _audioService.GetRecentAudioFiles(10);

                AudioCollectionView.ItemsSource = audioFiles;

                System.Diagnostics.Debug.WriteLine($"✅ Loaded {audioFiles.Count} audio files");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error loading audio: {ex.Message}");
            }
        }

        private async void OnVideoSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Videos video)
            {
                try
                {
                    // Navigate to video player page
                    await Navigation.PushAsync(new VideoPlayerPage(video));

                    // Deselect the item
                    ((CollectionView)sender).SelectedItem = null;
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", $"Cannot open video: {ex.Message}", "OK");
                }
            }
        }

        private async void OnAudioSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is AudioFile audio)
            {
                try
                {
                    // Navigate to audio player page
                    await Navigation.PushAsync(new AudioPlayerPage(audio));

                    // Deselect the item
                    ((CollectionView)sender).SelectedItem = null;
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Error", $"Cannot open audio: {ex.Message}", "OK");
                }
            }
        }

        private async void OnViewAllVideosClicked(object sender, EventArgs e)
        {
            try
            {
                // Navigate to full video list page
                var viewModel = new VideoListViewModel(_videoService);
                await Navigation.PushAsync(new VideoListPage(viewModel));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Cannot open videos: {ex.Message}", "OK");
            }
        }

        private async void OnViewAllAudioClicked(object sender, EventArgs e)
        {
            try
            {
                // Navigate to full audio list page
                var viewModel = new AudioListViewModel(_audioService);
                await Navigation.PushAsync(new AudioListPage(viewModel));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Cannot open audio list: {ex.Message}", "OK");
            }
        }
    }
}