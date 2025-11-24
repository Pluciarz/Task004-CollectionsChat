using CollectionsChat.Shared.Models;

namespace CollectionsChat.Client.Services
{
    public interface IChatGateway
    {
        Task EnsureConnectedAsync();
        Task<IEnumerable<ChatMessage>> GetHistoryAsync();
        Task SendMessageAsync(string authorName, string html, string? imageBase64);
    }
}
