using System;
using System.Collections.ObjectModel;
using System.Linq;
using DevExpress.AI.Demos;
using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.AIIntegration.Blazor.Chat.WebView;
using DevExpress.AIIntegration.Wpf.Chat;
using DevExpress.Xpf.DemoBase;
using Microsoft.AspNetCore.Components;

namespace AIDemo {
    public abstract class AgentModuleBase : DemoModule {
        AIChatControl chatControl;

        protected AIChatControl ChatControl => chatControl;

        protected abstract string ChatClientServiceKey { get; }
        protected abstract PromptSuggestion[] PromptSuggestions { get; }
        protected abstract string Icon { get; }
        protected abstract string Title { get; }
        protected abstract string Description { get; }
        protected virtual RenderFragment<BlazorChatMessage> MessageContentTemplate => null;

        protected virtual void InitializeAgentModule(AIChatControl moduleChatControl) {
            if(moduleChatControl == null)
                throw new ArgumentNullException(nameof(moduleChatControl));
            chatControl = moduleChatControl;
            MainWindow.CommonRibbon.ChatControl = chatControl;

            chatControl.ChatResponseProviderServiceKey = ChatClientServiceKey;
            chatControl.ContentFormat = ResponseContentFormat.Markdown;
            
            if(MessageContentTemplate != null)
                chatControl.MessageContentTemplate = MessageContentTemplate;
            else
                chatControl.MarkdownConvert += MarkdownConvert;
            
            if(Title != null) {
                chatControl.EmptyStateTemplate = builder => {
                    builder.OpenComponent<EmptyMessageAreaTemplate>(0);
                    builder.AddAttribute(1, "Icon", Icon);
                    builder.AddAttribute(2, "Title", Title);
                    builder.AddAttribute(3, "Description", Description);
                    builder.CloseComponent();
                };
            }
            chatControl.PromptSuggestions = new ObservableCollection<IPromptSuggestion>(PromptSuggestions);
        }

        void MarkdownConvert(object sender, AIChatControlMarkdownConvertEventArgs e) {
            string html = MarkdownRenderHelper.ToHtml(e.MarkdownText);
            e.HtmlText = (MarkupString)html;
        }
    }
}
