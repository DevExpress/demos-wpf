using System.Collections.Generic;
using AIDemo.Models;

namespace AIDemo.Services.AGUIServerTools {
    public interface IAGUIServerToolsOrderDataProvider {
        IEnumerable<OrderDetails> GetData();
    }
}
