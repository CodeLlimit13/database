namespace Matric2You.Views
{
    public partial class HomePage : ContentPage
    {
        

        public HomePage()
        {
            InitializeComponent();
        }

        private async void ChatBotClicked(object sender, EventArgs e)
        {
            // Example: navigate to To chatBot (refresh)
            await Shell.Current.GoToAsync(nameof(ChatBotPage)); 
        }

        private async void HomePageClicked(object sender, EventArgs e)
        {
            // Example: navigate to HomePage (refresh)
            await Shell.Current.GoToAsync(nameof(HomePage));

        }

        private async void ContentClicked(object sender, EventArgs e)
        {
            // Example: navigate to Content (refresh)
            await Shell.Current.GoToAsync(nameof(Content));

        }
    }
}