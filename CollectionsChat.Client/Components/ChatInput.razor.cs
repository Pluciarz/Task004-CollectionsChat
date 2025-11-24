using CollectionsChat.Client.Services;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;

namespace CollectionsChat.Client.Components
{
    public partial class ChatInput : ComponentBase
    {
        private ElementReference editorRef;
        private string? currentImageBase64;

        [Inject]
        private DataProvider DataProvider { get; set; } = default!;

        [Inject]
        private INotificationService NotificationService { get; set; } = default!;

        [Inject]
        private IJSRuntime JS { get; set; } = default!;

        [Inject]
        private ChatConnection ChatConnection { get; set; } = default!;

        private async Task ExecuteCommand(string command)
        {
            await JS.InvokeVoidAsync("chatEditor.execCommand", command);
        }

        private async Task SendMessageAsync()
        {
            var html = await JS.InvokeAsync<string>("chatEditor.getHtml", editorRef);
            if (string.IsNullOrWhiteSpace(html))
            {
                NotificationService.ShowInfo("Uzupełnij treść wiadomości.");
                return;
            }

            try
            {
                await DataProvider.SendMessageAsync(ChatConnection, html, currentImageBase64);
                await JS.InvokeVoidAsync("chatEditor.setHtml", editorRef, "");
                currentImageBase64 = null;
            }
            catch (Exception ex)
            {
                NotificationService.ShowError($"Nie udało się wysłać wiadomości: {ex.Message}");
            }
        }

        private async Task OnImageSelected(InputFileChangeEventArgs e)
        {
            var file = e.File;
            if (file is null)
            {
                return;
            }

            await using var stream = file.OpenReadStream(5 * 1024 * 1024);
            using var memory = new MemoryStream();
            await stream.CopyToAsync(memory);
            currentImageBase64 = Convert.ToBase64String(memory.ToArray());
        }
    }
}
