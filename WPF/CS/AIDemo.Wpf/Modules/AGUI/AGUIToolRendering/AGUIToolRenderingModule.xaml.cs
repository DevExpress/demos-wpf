using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.AIIntegration.Blazor.Chat.WebView;

namespace AIDemo {
    [DevExpress.Xpf.DemoBase.CodeFile("Modules/AGUI/AGUIToolRendering/AGUIToolRenderingModule.xaml")]
    [DevExpress.Xpf.DemoBase.CodeFile("Modules/AGUI/AGUIToolRendering/AGUIToolRenderingModule.xaml.(cs)")]
    [DevExpress.Xpf.DemoBase.CodeFile("Services/AGUIHost.cs")]
    [DevExpress.Xpf.DemoBase.CodeFile("Agents/AGUIToolRendering/AGUIToolRenderingFunctions.cs")]
    [DevExpress.Xpf.DemoBase.CodeFile("Modules/AGUI/AGUIToolRendering/AGUIToolRenderingMessageContentTemplate.razor")]
    public partial class AGUIToolRenderingModule : AGUISharedModuleBase {
        public const string ServiceKey = nameof(AGUIToolRenderingModule);

        public AGUIToolRenderingModule() {
            InitializeComponent();
            InitializeAgentModule(aiChatControl);
            ChatControl.MessageContentTemplate = (message) => (builder) => {
                builder.OpenComponent<AGUIToolRenderingMessageContentTemplate>(0);
                builder.AddAttribute(1, "Message", message);
                builder.CloseComponent();
            };
        }

        protected override string ChatClientServiceKey => ServiceKey;
        protected override PromptSuggestion[] PromptSuggestions => new[] {
             new PromptSuggestion("Weather in London", "Check the weather in the UK capital", "What's the weather in London?", true),
             new PromptSuggestion("Weather in Tokyo", "Check the weather in Japan's capital", "How's the weather looking in Tokyo?", true),
             new PromptSuggestion("Weather in New York", "Check the weather in New York (the Big Apple)", "Tell me about the weather in New York.", true)
        };
        protected override string Icon => "&#x1F324;&#xFE0F;";
        protected override string Title => "Ask about the weather in any city";
        protected override string Description => null;
    }
}
