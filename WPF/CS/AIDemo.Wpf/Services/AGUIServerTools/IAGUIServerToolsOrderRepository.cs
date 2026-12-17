using System.Collections.Generic;
using AIDemo.Models;

namespace AIDemo.Services.AGUIServerTools {
    public interface IAGUIServerToolsOrderRepository {
        IReadOnlyList<OrderSummary> GetOrders(string status = null);
        OrderDetails GetOrderDetails(string orderId);
        DeletedOrderResult DeleteOrder(string orderId);
    }
}
