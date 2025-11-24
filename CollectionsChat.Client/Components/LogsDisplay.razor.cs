using CollectionsChat.Client.Data;
using CollectionsChat.Client.Services;

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace CollectionsChat.Client.Components
{
    public partial class LogsDisplay : ComponentBase, IDisposable
    {
        private IReadOnlyCollection<SystemLog> logs = Array.Empty<SystemLog>();
        private bool handlersRegistered;
        private ElementReference logsRef;

        [Inject]
        private DataProvider DataProvider { get; set; } = default!;

        [Inject]
        private IJSRuntime JS { get; set; } = default!;

        protected override Task OnInitializedAsync()
        {
            // nasłuchujemy logów systemowych wysyłanych z huba
            if (!handlersRegistered)
            {
                logs = DataProvider.GetLogsSnapshot();
                DataProvider.LogsChanged += OnLogsChanged;
                handlersRegistered = true;
            }
            return Task.CompletedTask;
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await JS.InvokeVoidAsync("chatEditor.scrollToBottom", logsRef);
            }
        }

        public void Dispose()
        {
            if (handlersRegistered)
            {
                DataProvider.LogsChanged -= OnLogsChanged;
            }
        }

        private void OnLogsChanged()
        {
            logs = DataProvider.GetLogsSnapshot();
            InvokeAsync(async () =>
            {
                StateHasChanged();
                await JS.InvokeVoidAsync("chatEditor.scrollToBottom", logsRef);
            });
        }
    }
}
