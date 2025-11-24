using CollectionsChat.Client.Services;
using CollectionsChat.Shared.Models;

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace CollectionsChat.Client.Components
{
    public partial class ChatDisplay : ComponentBase, IDisposable
    {
        private IReadOnlyCollection<ChatMessage> messages = Array.Empty<ChatMessage>();
        private ElementReference messageListRef;
        private bool subscribed;

        [Inject]
        private DataProvider DataProvider { get; set; } = default!;

        [Inject]
        private IJSRuntime JS { get; set; } = default!;

        protected override Task OnInitializedAsync()
        {
            messages = DataProvider.GetMessagesSnapshot();
            Subscribe();
            return Task.CompletedTask;
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await ScrollAsync();
            }
        }

        private void Subscribe()
        {
            if (subscribed)
            {
                return;
            }

            DataProvider.MessagesChanged += OnMessagesChanged;
            subscribed = true;
        }

        private void OnMessagesChanged()
        {
            messages = DataProvider.GetMessagesSnapshot();
            InvokeAsync(async () =>
            {
                StateHasChanged();
                await ScrollAsync();
            });
        }

        private async Task ScrollAsync()
        {
            await JS.InvokeVoidAsync("chatEditor.scrollToBottom", messageListRef);
        }

        public void Dispose()
        {
            if (subscribed)
            {
                DataProvider.MessagesChanged -= OnMessagesChanged;
            }
        }
    }
}
