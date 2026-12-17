using System.Collections.Generic;
using System.Linq;
using DevExpress.DemoData.Models;
using DevExpress.Mvvm;
#if NET
using Microsoft.EntityFrameworkCore;
#else
using System.Data.Entity;
#endif

namespace EditorsDemo {
    public class SpinEditModuleViewModel : ViewModelBase {
        public SpinEditModuleViewModel() {
            if(IsInDesignMode) {
                OrderDetails = new List<OrderDetail>();
                Products = new List<Product>();
                return;
            }
            var context = NWindContext.Create();
            
            
            OrderDetails = context.OrderDetails.AsNoTracking().ToList();
            Products = context.Products.AsNoTracking().ToList();
        }
        public IList<OrderDetail> OrderDetails { get; }
        public IList<Product> Products { get; }
    }
}
