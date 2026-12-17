using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.AIIntegration.Blazor.Chat.WebView;
using DevExpress.AIIntegration.Wpf.Chat;

namespace AIDemo {
    public abstract class AGUISharedModuleBase : AgentModuleBase {
        protected override void InitializeAgentModule(AIChatControl moduleChatControl) {
            base.InitializeAgentModule(moduleChatControl);
            ChatControl.ContentFormat = ResponseContentFormat.PlainText;
            ChatControl.UseStreaming = false;
            ChatControl.ResponseReceived += ChatControl_ResponseReceived;
        }

        void ChatControl_ResponseReceived(object sender, AIChatControlResponseReceivedEventArgs e) {
            foreach(var message in e.Messages) {
                if(message.Visible == null && IsVisibleMessage(message))
                    message.Visible = true;
            }
        }

        
        
        
        protected virtual bool IsVisibleMessage(BlazorChatMessage message) {
            return false;
        }
    }
}
