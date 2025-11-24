using Microsoft.AspNetCore.Components;

namespace CollectionsChat.Client.Pages
{
    public partial class Home : ComponentBase
    {
        [Inject]
        private NavigationManager Navigation { get; set; } = default!;

        protected override void OnInitialized()
        {
            // domyślnie kierujemy bezpośrednio do czatu
            Navigation.NavigateTo("/chat", true);
        }
    }
}
