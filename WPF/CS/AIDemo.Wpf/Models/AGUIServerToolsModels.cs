using System;
using System.Collections.Generic;

namespace AIDemo.Models {
    public sealed class OrderSummary {
        public OrderSummary(string orderId, string customer, string status, DateOnly orderDate, decimal total) {
            OrderId = orderId;
            Customer = customer;
            Status = status;
            OrderDate = orderDate;
            Total = total;
        }

        public string OrderId { get; }
        public string Customer { get; }
        public string Status { get; }
        public DateOnly OrderDate { get; }
        public decimal Total { get; }
    }

    public sealed class OrderDetails {
        public OrderDetails(string orderId, string customer, string status, string priority, DateOnly orderDate,
            DateOnly? estimatedDelivery, string shipTo, decimal total, string notes, IReadOnlyList<OrderLine> lines) {
            OrderId = orderId;
            Customer = customer;
            Status = status;
            Priority = priority;
            OrderDate = orderDate;
            EstimatedDelivery = estimatedDelivery;
            ShipTo = shipTo;
            Total = total;
            Notes = notes;
            Lines = lines;
        }

        public string OrderId { get; }
        public string Customer { get; }
        public string Status { get; }
        public string Priority { get; }
        public DateOnly OrderDate { get; }
        public DateOnly? EstimatedDelivery { get; }
        public string ShipTo { get; }
        public decimal Total { get; }
        public string Notes { get; }
        public IReadOnlyList<OrderLine> Lines { get; }
    }

    public sealed class OrderLine {
        public OrderLine(string productId, string product, int quantity, decimal unitPrice) {
            ProductId = productId;
            Product = product;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }

        public string ProductId { get; }
        public string Product { get; }
        public int Quantity { get; }
        public decimal UnitPrice { get; }
        public decimal Amount => Quantity * UnitPrice;
    }

    public sealed class DeletedOrderResult {
        public DeletedOrderResult(string orderId, OrderDetails order, bool deleted, string message) {
            OrderId = orderId;
            Order = order;
            Deleted = deleted;
            Message = message;
        }

        public string OrderId { get; }
        public OrderDetails Order { get; }
        public bool Deleted { get; }
        public string Message { get; }
    }
}
