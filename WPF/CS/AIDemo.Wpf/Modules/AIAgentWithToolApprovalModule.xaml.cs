using DevExpress.AIIntegration.Blazor.Chat.WebView;

namespace AIDemo {
    public partial class AIAgentWithToolApprovalModule : AgentModuleBase {
        public const string ServiceKey = nameof(AIAgentWithToolApprovalModule);

        public AIAgentWithToolApprovalModule() {
            InitializeComponent();
            InitializeAgentModule(aiChatControl);
        }

        protected override string ChatClientServiceKey => ServiceKey;
        protected override PromptSuggestion[] PromptSuggestions => new[] {
            new PromptSuggestion("Update inactive accounts", "Move inactive Texas accounts to the Tier 2 service level.", "Move all inactive accounts in Texas to the Tier 2 service level.", false),
            new PromptSuggestion("Remind late payers", "Send a payment reminder to clients with overdue invoices.", "Send a payment reminder to all clients with overdue invoices.", false),
            new PromptSuggestion("Archive old orders", "Archive all orders placed before 2020.", "Archive all orders placed before 2020.", false)
        };
        protected override string Icon => "&#x1F6E1;&#xFE0F;";
        protected override string Title => "AI Chat with Tool Calling Approval";
        protected override string Description =>
            "For your security, sensitive AI actions require your final review and approval before execution.\n" +
            "Choose a suggestion below or enter your own prompt.";
    }
}
