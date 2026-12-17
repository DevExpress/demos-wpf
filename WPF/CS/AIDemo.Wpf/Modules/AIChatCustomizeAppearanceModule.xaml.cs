using DevExpress.AIIntegration.Blazor.Chat;
using Microsoft.AspNetCore.Components;

namespace AIDemo {
    public partial class AIChatCustomizeAppearanceModule {
        readonly RenderFragment<BlazorChatMessage> messageTemplate = message => builder => {
            builder.OpenComponent<AIChatCustomizeAppearanceMessageTemplate>(0);
            builder.AddAttribute(1, nameof(AIChatCustomizeAppearanceMessageTemplate.Context), message);
            builder.CloseComponent();
        };

        public AIChatCustomizeAppearanceModule() {
            InitializeComponent();
            MainWindow.CommonRibbon.ChatControl = aiChatControl;

            UpdateContentFormat();
            UpdateMessageTemplate();
        }

        void OnCustomMessageAppearanceChanged(object sender, System.Windows.RoutedEventArgs e) {
            UpdateMessageTemplate();
        }

        void OnRichFormattedResponsesChanged(object sender, System.Windows.RoutedEventArgs e) {
            UpdateContentFormat();
            UpdateMessageTemplate();
        }

        void UpdateContentFormat() {
            aiChatControl.ContentFormat = RenderMarkdown ? ResponseContentFormat.Markdown : ResponseContentFormat.PlainText;
        }

        void UpdateMessageTemplate() {
            bool customMessageAppearance = customMessageAppearanceCheckEdit.IsChecked == true;
            aiChatControl.MessageTemplate = customMessageAppearance ? messageTemplate : null;
            aiChatControl.MessageContentTemplate = customMessageAppearance ? null : CreateMessageContentTemplate(RenderMarkdown);
        }

        static RenderFragment<BlazorChatMessage> CreateMessageContentTemplate(bool renderMarkdown) {
            return message => builder => {
                builder.OpenComponent<AIChatCustomizeAppearanceMessageContentTemplate>(0);
                builder.AddAttribute(1, nameof(AIChatCustomizeAppearanceMessageContentTemplate.Context), message);
                builder.AddAttribute(2, nameof(AIChatCustomizeAppearanceMessageContentTemplate.RenderMarkdown), renderMarkdown);
                builder.CloseComponent();
            };
        }

        bool RenderMarkdown => richFormattedResponsesCheckEdit.IsChecked == true;
    }
}
