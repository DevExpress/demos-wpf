#if NET
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using DevExpress.AIIntegration.Agents.Workflows;
using DevExpress.AIIntegration.Blazor.Chat;
using Microsoft.Extensions.AI;

namespace AIDemo {
    
    
    public static class PurchaseChatHistory {
        static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();

        static JsonSerializerOptions CreateJsonOptions() {
            var options = new JsonSerializerOptions(AIJsonUtilities.DefaultOptions) { WriteIndented = false };
            options.AddWorkflowContentTypes();
            return options;
        }

        public static WorkflowRun GetRun(BlazorChatMessage message) =>
            message.Contents.OfType<WorkflowRunContent>().LastOrDefault()?.Run;

        public static WorkflowRun GetLatestRun(IEnumerable<BlazorChatMessage> messages) =>
            messages.Select(GetRun).LastOrDefault(run => run != null);

        
        public static string Save(IEnumerable<BlazorChatMessage> messages) {
            var history = new List<ChatMessage>();
            foreach(BlazorChatMessage message in messages) {
                if(message.Role == ChatMessageRole.User)
                    history.Add(new ChatMessage(ChatRole.User, CompactContents(message.Contents)));
                else if(message.Role == ChatMessageRole.Assistant)
                    history.Add(new ChatMessage(ChatRole.Assistant, CompactContents(message.Contents)));
            }
            return JsonSerializer.Serialize(history, JsonOptions);
        }

        public static List<BlazorChatMessage> Load(string json) {
            List<ChatMessage> history = JsonSerializer.Deserialize<List<ChatMessage>>(json, JsonOptions) ?? new List<ChatMessage>();
            var result = new List<BlazorChatMessage>();
            foreach(ChatMessage message in history) {
                var restored = new BlazorChatMessage(message.Role, message.Contents.ToList());
                
                if(message.Role == ChatRole.User && string.IsNullOrEmpty(message.Text))
                    restored.Visible = false;
                result.Add(restored);
            }
            return result;
        }

        
        static List<AIContent> CompactContents(IReadOnlyList<AIContent> contents) {
            var result = new List<AIContent>();
            WorkflowRunContent latestSnapshot = contents.OfType<WorkflowRunContent>().LastOrDefault();
            foreach(AIContent content in contents) {
                if(content is WorkflowRunContent && content != latestSnapshot)
                    continue;
                if(IsPlainText(content) && result.Count > 0 && IsPlainText(result[result.Count - 1]))
                    result[result.Count - 1] = new TextContent(((TextContent)result[result.Count - 1]).Text + ((TextContent)content).Text);
                else
                    result.Add(content);
            }
            return result;
        }

        static bool IsPlainText(AIContent content) =>
            content is TextContent text && text.Annotations == null && text.AdditionalProperties == null;
    }
}
#endif
