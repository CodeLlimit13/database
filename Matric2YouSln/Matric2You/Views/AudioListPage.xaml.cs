using Matric2You.Models;
using Matric2You.ViewModels;

namespace Matric2You.Views
{
    public partial class AudioListPage : ContentPage
    {
        private readonly AudioListViewModel _viewModel;

        public AudioListPage(AudioListViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadAudioFiles();
        }

        private async void OnAudioSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is AudioFile audio)
            {
                // Navigate to audio player page
                await Navigation.PushAsync(new AudioPlayerPage(audio));

                // Deselect the item
                ((CollectionView)sender).SelectedItem = null;
            }
        }
    }
}