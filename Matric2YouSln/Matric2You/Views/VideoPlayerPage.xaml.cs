using Matric2You.Models;
using System.IO;

namespace Matric2You.Views
{
    public partial class VideoPlayerPage : ContentPage
    {
        private readonly Videos _video;

        public VideoPlayerPage(Videos video)
        {
            InitializeComponent();
            _video = video;
            BindingContext = _video;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (!File.Exists(_video.FilePath))
            {
                DisplayAlert("Error", $"Video file not found:\n{_video.FilePath}", "OK");
                return;
            }

            // Auto-play the video when page appears
            mediaElement.Play();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            // Stop the video when leaving the page
            mediaElement.Stop();
        }

        private async void OnPreviousClicked(object sender, EventArgs e)
        {
            // TODO: Implement previous video logic
            await DisplayAlert("Previous", "Previous video functionality not yet implemented", "OK");
        }

        private async void OnNextClicked(object sender, EventArgs e)
        {
            // TODO: Implement next video logic
            await DisplayAlert("Next", "Next video functionality not yet implemented", "OK");
        }
    }
}