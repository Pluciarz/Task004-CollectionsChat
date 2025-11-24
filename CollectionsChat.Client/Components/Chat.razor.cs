using CollectionsChat.Client.Services;

using Microsoft.AspNetCore.Components;

namespace CollectionsChat.Client.Components
{
    public partial class Chat : ComponentBase
    {
        private bool initialized;

        [Inject]
        private DataProvider DataProvider { get; set; } = default!;

        [Inject]
        private ChatConnection ChatConnection { get; set; } = default!;

        protected override async Task OnInitializedAsync()
        {
            if (initialized)
            {
                return;
            }

            await DataProvider.EnsureLoggedInAsync();
            await DataProvider.EnsureConnectedAsync(ChatConnection);
            await DataProvider.RefreshCurrentUserNameAsync();
            initialized = true;
        }
    }
}
