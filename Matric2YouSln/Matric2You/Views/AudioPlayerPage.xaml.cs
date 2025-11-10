using Matric2You.Models;
using System.IO;

namespace Matric2You.Views
{
    public partial class AudioPlayerPage : ContentPage
    {
        private readonly AudioFile _audio;

        public AudioPlayerPage(AudioFile audio)
        {
            InitializeComponent();
            _audio = audio;
            BindingContext = _audio;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            if (!File.Exists(_audio.FilePath))
            {
                DisplayAlert("Error", $"Audio file not found:\n{_audio.FilePath}", "OK");
                return;
            }

            // Auto-play the audio when page appears
            mediaElement.Play();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            // Stop the audio when leaving the page
            mediaElement.Stop();
        }

        private async void OnPreviousClicked(object sender, EventArgs e)
        {
            // TODO: Implement previous audio logic
            await DisplayAlert("Previous", "Previous audio functionality not yet implemented", "OK");
        }

        private async void OnNextClicked(object sender, EventArgs e)
        {
            // TODO: Implement next audio logic
            await DisplayAlert("Next", "Next audio functionality not yet implemented", "OK");
        }
    }
}