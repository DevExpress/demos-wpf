using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using AGUI.Abstractions;
using AIDemo.Models;
using DevExpress.AIIntegration.Blazor.Chat;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.AI;

namespace AIDemo {
    public partial class AGUIHITLMessageContentTemplate : ComponentBase {
        [Parameter] public BlazorChatMessage Message { get; set; }
        [Parameter] public Func<List<AIContent>, Task<bool>> SendContentsAsync { get; set; }
        [CascadingParameter] public DxAIChat Chat { get; set; }

        static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        BlazorChatMessage renderedMessage;
        PurchaseOrderProcess process;
        PurchaseOrder issuedPurchaseOrder;
        InterruptRequestContent interruptRequest;
        PurchaseOrderApprovalRequest approval;
        bool approvalResponded;
        string approvalMessage;
        bool? approved;

        bool HasFailed => process?.Status == PurchaseOrderProcessStatus.Failed;

        bool ShowApprovalCard => interruptRequest != null
            && approval?.PurchaseOrder != null
            && process?.Status == PurchaseOrderProcessStatus.AwaitingApproval;

        protected override void OnParametersSet() {
            
            
            if(!ReferenceEquals(renderedMessage, Message)) {
                renderedMessage = Message;
                process = Message.Contents.OfType<OrderProcessContent>().Select(content => content.Process).LastOrDefault();
                issuedPurchaseOrder = Message.Contents.OfType<IssuedOrderContent>().Select(content => content.PurchaseOrder).LastOrDefault();
                interruptRequest = Message.Contents.OfType<InterruptRequestContent>().FirstOrDefault();
                approval = ReadApprovalRequest(interruptRequest);
            }
            
            
            if(!approvalResponded && ShowApprovalCard && IsFollowedByUserMessage())
                SetResponse(false);
        }

        bool IsFollowedByUserMessage() {
            var messages = Chat?.SaveMessages();
            if(messages == null)
                return false;
            return messages
                .SkipWhile(message => !ReferenceEquals(message, Message))
                .Skip(1)
                .Any(message => message.Role == ChatMessageRole.User && !message.Contents.OfType<InterruptResponseContent>().Any());
        }

        void SetResponse(bool isApproved) {
            approvalResponded = true;
            approved = isApproved;
            approvalMessage = $"Purchase order {(isApproved ? "approved" : "rejected")}";
        }

        async Task RespondAsync(bool isApproved) {
            if(approvalResponded || !ShowApprovalCard)
                return;

            SetResponse(isApproved);
            var decision = new ApprovalDecision(isApproved ? "approve" : "reject", approval.PurchaseProcessId, approval.PurchaseOrder);
            bool delivered = false;
            try {
                delivered = await SendContentsAsync(new List<AIContent> {
                    new InterruptResponseContent(interruptRequest.RequestId) {
                        Payload = JsonSerializer.SerializeToElement(decision, JsonOptions)
                    }
                });
            } finally {
                
                if(!delivered) {
                    approvalResponded = false;
                    approved = null;
                    approvalMessage = null;
                    StateHasChanged();
                }
            }
        }

        static PurchaseOrderApprovalRequest ReadApprovalRequest(InterruptRequestContent request) {
            if(request?.Metadata == null || request.Metadata.Value.ValueKind != JsonValueKind.Object)
                return null;
            try {
                return request.Metadata.Value.Deserialize<PurchaseOrderApprovalRequest>(JsonOptions);
            } catch(JsonException) {
                return null;
            }
        }

        string GetResultMessageCssClass() {
            var cssClass = "dx-hitl-result-message d-flex align-items-center gap-2 p-2 w-100";
            return approved == false ? cssClass + " dx-hitl-rejected" : cssClass;
        }
    }
}
