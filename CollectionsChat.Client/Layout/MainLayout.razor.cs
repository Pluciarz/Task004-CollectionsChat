using CollectionsChat.Client.Services;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace CollectionsChat.Client.Layout
{
    public partial class MainLayout : LayoutComponentBase, IDisposable
    {
        private string userName = "Anonim";

        [Inject]
        private JwtAuthenticationStateProvider AuthProvider { get; set; } = default!;

        [Inject]
        private DataProvider DataProvider { get; set; } = default!;

        [CascadingParameter]
        private Task<AuthenticationState>? AuthStateTask { get; set; }

        protected override async Task OnInitializedAsync()
        {
            await DataProvider.EnsureLoggedInAsync();
            await LoadUserNameAsync();
            AuthProvider.AuthenticationStateChanged += OnAuthStateChanged;
        }

        private async Task LoadUserNameAsync()
        {
            var state = AuthStateTask is not null ? await AuthStateTask : await AuthProvider.GetAuthenticationStateAsync();
            userName = state.User.Identity?.Name ?? "Anonim";
            StateHasChanged();
        }

        private async void OnAuthStateChanged(Task<AuthenticationState> task)
        {
            var state = await task;
            userName = state.User.Identity?.Name ?? "Anonim";
            StateHasChanged();
        }

        public void Dispose()
        {
            AuthProvider.AuthenticationStateChanged -= OnAuthStateChanged;
        }
    }
}
