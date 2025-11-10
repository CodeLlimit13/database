using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using YourApp.Services;

namespace Matric2You.ModelView
{
    public partial class ChatBotViewModel : ObservableObject
    {
        private readonly AzureChatService _chatService;

        [ObservableProperty] string userInput;
        public ObservableCollection<string> Messages { get; } = new();

        public ChatBotViewModel(AzureChatService chatService)
        {
            _chatService = chatService;
        }

        [RelayCommand]
        async Task SendMessage()
        {
            if (string.IsNullOrWhiteSpace(UserInput)) return;

            Messages.Add($"You: {UserInput}");
            var reply = await _chatService.SendMessageAsync(UserInput);
            Messages.Add($"Bot: {reply}");

            UserInput = string.Empty;
        }
    }
}
