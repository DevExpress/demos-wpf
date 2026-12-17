using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using AGUI.Abstractions;
using AIDemo.Models;
using Microsoft.Extensions.AI;

namespace AIDemo.Agents.AGUIHITL {
    
    public static class AGUIHITLWorkflowMessages {
        const string ActivityType = "PURCHASE_ORDER_FLOW";
        public const string PurchaseOrderIssuedEventName = "purchase-order-issued";
        public const string PurchaseOrderRejectedEventName = "purchase-order-rejected";

        static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        static readonly JsonElement ApprovalResponseSchema = JsonDocument.Parse(@"
{
  ""type"": ""object"",
  ""properties"": {
    ""action"": { ""type"": ""string"", ""enum"": [""approve"", ""reject""] },
    ""purchaseProcessId"": { ""type"": ""string"" },
    ""purchaseOrder"": { ""type"": ""object"" }
  },
  ""required"": [""action"", ""purchaseProcessId""]
}").RootElement.Clone();

        
        public static ChatResponseUpdate ProcessUpdate(PurchaseOrderProcess process) {
            return new ChatResponseUpdate {
                Role = ChatRole.Assistant,
                RawRepresentation = new ActivitySnapshotEvent {
                    MessageId = process.Id,
                    ActivityType = ActivityType,
                    Replace = true,
                    Content = JsonSerializer.SerializeToElement(process, JsonOptions)
                }
            };
        }

        
        public static ChatResponseUpdate ApprovalRequest(string processId, PurchaseOrder purchaseOrder) {
            return new ChatResponseUpdate {
                Role = ChatRole.Assistant,
                Contents = new List<AIContent> {
                    new InterruptRequestContent($"approve-{processId}") {
                        Reason = InterruptReasons.Confirmation,
                        Message = "Approve or reject the purchase order draft.",
                        Metadata = JsonSerializer.SerializeToElement(new PurchaseOrderApprovalRequest(processId, purchaseOrder), JsonOptions),
                        ResponseSchema = ApprovalResponseSchema
                    }
                }
            };
        }

        public static ChatResponseUpdate TextUpdate(string text) {
            return new ChatResponseUpdate {
                Role = ChatRole.Assistant,
                Contents = new List<AIContent> { new TextContent(text) }
            };
        }

        public static ChatResponseUpdate IssuedPurchaseOrder(PurchaseOrder purchaseOrder) {
            return new ChatResponseUpdate {
                Role = ChatRole.Assistant,
                RawRepresentation = new CustomEvent {
                    Name = PurchaseOrderIssuedEventName,
                    Value = JsonSerializer.SerializeToElement(purchaseOrder, JsonOptions)
                }
            };
        }

        public static bool TryReadApprovalDecision(IEnumerable<ChatMessage> messages, out ApprovalDecision decision) {
            decision = null;
            
            var response = messages.LastOrDefault()?.Contents
                .OfType<InterruptResponseContent>()
                .LastOrDefault();
            if(response?.Payload == null || response.Payload.Value.ValueKind != JsonValueKind.Object)
                return false;
            decision = response.Payload.Value.Deserialize<ApprovalDecision>(JsonOptions);
            return decision != null;
        }
    }
}
