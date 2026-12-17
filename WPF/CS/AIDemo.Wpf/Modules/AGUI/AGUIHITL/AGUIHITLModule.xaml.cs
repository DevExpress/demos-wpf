using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGUI.Abstractions;
using AIDemo.Models;
using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.AIIntegration.Blazor.Chat.WebView;
using Microsoft.Extensions.AI;

namespace AIDemo {
    [DevExpress.Xpf.DemoBase.CodeFile("Modules/AGUI/AGUIHITL/AGUIHITLModule.xaml")]
    [DevExpress.Xpf.DemoBase.CodeFile("Modules/AGUI/AGUIHITL/AGUIHITLModule.xaml.(cs)")]
    [DevExpress.Xpf.DemoBase.CodeFile("Services/AGUIHost.cs")]
    [DevExpress.Xpf.DemoBase.CodeFile("Agents/AGUIHITL/AGUIHITLServerSideChatClient.cs")]
    [DevExpress.Xpf.DemoBase.CodeFile("Agents/AGUIHITL/AGUIHITLWorkflowRunner.cs")]
    [DevExpress.Xpf.DemoBase.CodeFile("Agents/AGUIHITL/AGUIHITLClientSideChatClient.cs")]
    [DevExpress.Xpf.DemoBase.CodeFile("Modules/AGUI/AGUIHITL/AGUIHITLMessageContentTemplate.razor")]
    public partial class AGUIHITLModule : AGUISharedModuleBase {
        public const string ServiceKey = nameof(AGUIHITLModule);

        public AGUIHITLModule() {
            InitializeComponent();
            InitializeAgentModule(aiChatControl);
            Func<List<AIContent>, Task<bool>> sendContentsAsync = SendContentsAsync;
            ChatControl.MessageContentTemplate = (message) => (builder) => {
                builder.OpenComponent<AGUIHITLMessageContentTemplate>(0);
                builder.AddAttribute(1, "Message", message);
                builder.AddAttribute(2, "SendContentsAsync", sendContentsAsync);
                builder.CloseComponent();
            };
        }

        protected override bool IsVisibleMessage(BlazorChatMessage message) {
            return message.Contents.Any(content => content is TextContent
                || content is InterruptRequestContent
                || content is IssuedOrderContent
                || content is OrderProcessContent);
        }

        
        
        
        async Task<bool> SendContentsAsync(List<AIContent> contents) {
            bool responseReceived = false;
            EventHandler<AIChatControlResponseReceivedEventArgs> onResponseReceived = (sender, e) => responseReceived = true;
            ChatControl.ResponseReceived += onResponseReceived;
            try {
                await ChatControl.SendMessageAsync(contents);
            } finally {
                ChatControl.ResponseReceived -= onResponseReceived;
            }
            return responseReceived;
        }

        protected override string ChatClientServiceKey => ServiceKey;
        protected override PromptSuggestion[] PromptSuggestions => new[] {
            new PromptSuggestion("Draft PO", "Prepare the purchase order from the selected requisition",
                "Raise a purchase order for 40 monitors (model DesktopLED 21) from Contoso Office Supplies. Ship the order to the LA office.", true)
        };
        protected override string Icon => "&#x1F4DD;";
        protected override string Title => "Prepare a purchase order";
        protected override string Description => null;
    }
}
