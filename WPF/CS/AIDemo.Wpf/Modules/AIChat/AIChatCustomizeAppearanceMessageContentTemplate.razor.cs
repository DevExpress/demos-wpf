using DevExpress.AIIntegration.Blazor.Chat;
using Microsoft.AspNetCore.Components;

namespace AIDemo {
    public partial class AIChatCustomizeAppearanceMessageContentTemplate : ComponentBase {
        [Parameter] public BlazorChatMessage Context { get; set; }
        [Parameter] public bool RenderMarkdown { get; set; }
    }
}
