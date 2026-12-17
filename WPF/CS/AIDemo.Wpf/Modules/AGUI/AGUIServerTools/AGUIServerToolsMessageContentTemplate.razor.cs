using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Threading.Tasks;
using AIDemo.Models;
using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.Blazor;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.AI;

namespace AIDemo {
    public partial class AGUIServerToolsMessageContentTemplate : ComponentBase {
        [Parameter] public BlazorChatMessage Message { get; set; }
        [Parameter] public Func<string, Task> ShowOrderDetailsAsync { get; set; }
        [Parameter] public Func<OrderSummary, Task> DeleteOrderAsync { get; set; }

        static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        
        IEnumerable<T> GetToolResults<T>(string toolName) where T : class {
            foreach(var functionCall in Message.FunctionCalls) {
                if(functionCall.Request?.Name != toolName)
                    continue;
                var value = ReadToolResult<T>(functionCall.Result);
                if(value != null)
                    yield return value;
            }
        }

        static T ReadToolResult<T>(FunctionResultContent result) where T : class {
            var json = result?.Result as string;
            if(string.IsNullOrWhiteSpace(json))
                return null;
            try {
                return JsonSerializer.Deserialize<T>(json, JsonOptions);
            } catch(JsonException) {
                return null;
            }
        }

        async Task SelectOrderAsync(string orderId) {
            if(ShowOrderDetailsAsync != null)
                await ShowOrderDetailsAsync(orderId);
        }

        async Task OnDataItemDeletingAsync(GridDataItemDeletingEventArgs args) {
            var order = (OrderSummary)args.DataItem;
            if(DeleteOrderAsync != null)
                await DeleteOrderAsync(order);
        }

        static string FormatDate(DateOnly date) => date.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);

        static string GetStatusClass(string status) {
            string suffix;
            switch(status.ToLowerInvariant()) {
                case "shipped":
                    suffix = "shipped";
                    break;
                case "ready to ship":
                    suffix = "ready";
                    break;
                case "on hold":
                    suffix = "hold";
                    break;
                default:
                    suffix = "processing";
                    break;
            }
            return $"dx-status-badge d-inline-flex align-items-center mw-100 overflow-hidden dx-status-{suffix}";
        }

        static string GetPriorityClass(string priority) {
            string suffix;
            switch(priority.ToLowerInvariant()) {
                case "priority":
                case "expedited":
                case "review":
                    suffix = priority.ToLowerInvariant();
                    break;
                default:
                    suffix = "standard";
                    break;
            }
            return $"dx-priority-indicator dx-priority-{suffix}";
        }
    }
}
