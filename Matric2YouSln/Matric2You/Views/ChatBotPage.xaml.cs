using Matric2You.ModelView;

namespace Matric2You.Views
{
    public partial class ChatBotPage : ContentPage
    {
        

        public ChatBotPage(ChatBotViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}