using Matric2You.Services;
using Matric2You.Views;

namespace Matric2You
{
    public partial class App : Application
    {
        public App(VideoService videoService, AudioService audioService)
        {
            InitializeComponent();

            // Set the main page with both services injected
            MainPage = new NavigationPage(new Content(videoService, audioService));
        }
    }
}