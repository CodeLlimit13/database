using Matric2You.Views;

namespace Matric2You
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Routing for the 3 pages
            Routing.RegisterRoute(nameof(ChatBotPage), typeof(ChatBotPage));
            Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
            Routing.RegisterRoute(nameof(Content), typeof(Content));
        }
    }
}
