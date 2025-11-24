using CollectionsChat.Client.Services;
using CollectionsChat.Shared.Models;

using Microsoft.AspNetCore.Components;

namespace CollectionsChat.Client.Components
{
    public partial class ActiveUsers : ComponentBase, IDisposable
    {
        private readonly List<ChatUser> users = new();
        private string currentUserName = string.Empty;
        private bool isTeacher;
        private bool handlersRegistered;

        [Inject]
        private DataProvider DataProvider { get; set; } = default!;

        [Inject]
        private ChatConnection ChatConnection { get; set; } = default!;

        protected override async Task OnInitializedAsync()
        {
            RegisterHandlers();
            await EnsureUserAsync();
            users.Clear();
            users.AddRange(DataProvider.GetActiveUsersSnapshot());
        }

        private void RegisterHandlers()
        {
            if (handlersRegistered)
            {
                return;
            }

            DataProvider.ActiveUsersChanged += OnActiveUsersChanged;
            handlersRegistered = true;
        }

        private async Task EnsureUserAsync()
        {
            await DataProvider.RefreshCurrentUserNameAsync();
            currentUserName = DataProvider.CurrentUserName;
            isTeacher = string.Equals(currentUserName, "Administrator", StringComparison.Ordinal);
        }

        private void OnActiveUsersChanged()
        {
            users.Clear();
            users.AddRange(DataProvider.GetActiveUsersSnapshot());
            InvokeAsync(StateHasChanged);
        }

        public void Dispose()
        {
            if (handlersRegistered)
            {
                DataProvider.ActiveUsersChanged -= OnActiveUsersChanged;
            }
        }
    }
}
