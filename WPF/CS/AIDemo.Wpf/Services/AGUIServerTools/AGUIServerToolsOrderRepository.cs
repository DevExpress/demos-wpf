using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using AGUI.Server;
using AIDemo.Models;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Memory;

namespace AIDemo.Services.AGUIServerTools {
    
    
    public sealed class AGUIServerToolsOrderRepository : IAGUIServerToolsOrderRepository {
        readonly IMemoryCache memoryCache;
        readonly IAGUIServerToolsOrderDataProvider orderDataProvider;

        public AGUIServerToolsOrderRepository(IMemoryCache memoryCache, IAGUIServerToolsOrderDataProvider orderDataProvider) {
            this.memoryCache = memoryCache;
            this.orderDataProvider = orderDataProvider;
        }

        string ConversationKey => $"OrderState_{GetThreadId() ?? "default"}";

        
        
        static string GetThreadId() {
            var options = FunctionInvokingChatClient.CurrentContext?.Options;
            return options != null && options.TryGetRunAgentInput(out var input) ? input.ThreadId : null;
        }

        List<OrderDetails> GetConversationOrders() {
            return memoryCache.GetOrCreate(ConversationKey, entry => {
                entry.SlidingExpiration = TimeSpan.FromHours(1);
                return new List<OrderDetails>(orderDataProvider.GetData());
            });
        }

        void SetConversationOrders(List<OrderDetails> orders) {
            memoryCache.Set(ConversationKey, orders, new MemoryCacheEntryOptions {
                SlidingExpiration = TimeSpan.FromHours(1)
            });
        }

        [Description("Returns a compact list of open sales orders, optionally filtered by status.")]
        public IReadOnlyList<OrderSummary> GetOrders(
            [Description("The order status to filter by: Processing, Ready to ship, Shipped, or On hold. Omit to return all orders.")] string status = null) {
            var orders = GetConversationOrders();
            return orders
                .Where(o => string.IsNullOrWhiteSpace(status) || IsSameStatus(o.Status, status))
                .Select(o => new OrderSummary(
                    o.OrderId,
                    o.Customer,
                    o.Status,
                    o.OrderDate,
                    o.Total)).ToList();
        }

        
        static bool IsSameStatus(string orderStatus, string status) {
            return string.Equals(NormalizeStatus(orderStatus), NormalizeStatus(status), StringComparison.OrdinalIgnoreCase);
        }

        static string NormalizeStatus(string status) {
            return new string(status.Where(char.IsLetter).ToArray());
        }

        [Description("Returns detailed information for a specific sales order.")]
        public OrderDetails GetOrderDetails([Description("The sales order id, for example PO-238630.")] string orderId) {
            var orders = GetConversationOrders();
            return orders.FirstOrDefault(o =>
                string.Equals(o.OrderId, orderId, StringComparison.OrdinalIgnoreCase));
        }

        [Description("Deletes a sales order.")]
        public DeletedOrderResult DeleteOrder([Description("The sales order id, for example PO-238630.")] string orderId) {
            var orders = GetConversationOrders();
            var deletedOrder = orders.FirstOrDefault(o =>
                string.Equals(o.OrderId, orderId, StringComparison.OrdinalIgnoreCase));

            if(deletedOrder == null)
                return new DeletedOrderResult(orderId, null, false, $"Order {orderId} was not found.");

            orders.Remove(deletedOrder);
            SetConversationOrders(orders);
            return new DeletedOrderResult(orderId, deletedOrder, true, $"Order {deletedOrder.OrderId} was deleted.");
        }
    }
}
