#if NET
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text.Json.Serialization;

namespace AIDemo.Agents.WorkflowVisualization {
    
    

    
    public sealed class PurchaseRequest {
        public string Item { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string CostCenter { get; set; }
        public DateTime NeededBy { get; set; }
        [JsonIgnore]
        public decimal Total => UnitPrice * Quantity;

        public PurchaseRequest Clone() => (PurchaseRequest)MemberwiseClone();
    }

    public sealed class SupplierOffer {
        public string SupplierId { get; set; }
        public string Name { get; set; }
        public decimal UnitPrice { get; set; }
        public int DeliveryDays { get; set; }
        public string Rating { get; set; }
        public decimal Total { get; set; }
        public bool IsLate { get; set; }

        public SupplierOffer Clone() => (SupplierOffer)MemberwiseClone();
    }

    public sealed class BudgetCheck {
        public bool IsInCatalog { get; set; }
        public decimal Total { get; set; }
        public decimal Available { get; set; }
        public bool IsOverBudget { get; set; }
        public bool NeedsApproval { get; set; }
    }

    public sealed class PurchaseOrderInfo {
        public string Number { get; set; }
        public string Supplier { get; set; }
        public decimal Total { get; set; }
        public int DeliveryDays { get; set; }
    }

    
    public sealed class PurchaseCase {
        public string RequestId { get; set; }
        public string Text { get; set; }
        public PurchaseRequest Request { get; set; }
        public string ConfirmedBy { get; set; }
        public BudgetCheck Budget { get; set; }
        
        public bool IsRevisedAfterRejection { get; set; }
        public List<SupplierOffer> Offers { get; set; }
        public SupplierOffer Supplier { get; set; }
        public string ApprovedBy { get; set; }
        public string ManagerComment { get; set; }
        public PurchaseOrderInfo Order { get; set; }

        public PurchaseCase Clone() => (PurchaseCase)MemberwiseClone();
    }

    public enum RequestFormMode { New, OverBudget, Rejected }

    public sealed class RequestForm {
        public PurchaseCase Purchase { get; set; }
        public RequestFormMode Mode { get; set; }
        
        public int OriginalQuantity { get; set; }
    }

    public sealed class RequestFormAnswer {
        public bool Confirmed { get; set; }
        public PurchaseRequest Request { get; set; }
    }

    public sealed class SupplierChoiceRequest {
        public PurchaseCase Purchase { get; set; }
        public string RecommendedSupplierId { get; set; }
    }

    public sealed class SupplierChoiceAnswer {
        public string SupplierId { get; set; }
    }

    
    public sealed class ManagerApprovalRequest {
        public PurchaseCase Purchase { get; set; }
    }

    public sealed class ManagerDecision {
        public bool Approved { get; set; }
        public string Comment { get; set; }
    }

    public sealed class PurchaseRequestDraft {
        [Description("What the employee wants to buy, in a few words, for example 'laptops for designers'")]
        public string Item { get; set; } = "";

        [Description("Item category: laptop, chair, tablet, monitor, desk, or other")]
        public string Category { get; set; } = "other";

        [Description("Number of items; 1 when the message does not say")]
        public int Quantity { get; set; } = 1;

        [Description("Price of one item in USD that the message mentions; 0 when the message does not say")]
        public decimal UnitPrice { get; set; }

        [Description("Department that pays: Design, Support, Sales, or Marketing. Guess it from the people the items are for")]
        public string CostCenter { get; set; } = "";

        [Description("Date when the items are needed, in the yyyy-MM-dd format. Resolve relative dates from today's date. Empty when the message does not say")]
        public string NeededBy { get; set; } = "";
    }

    public sealed class SupplierRecommendationDraft {
        [Description("ID of the recommended supplier, exactly as in the list of offers")]
        public string SupplierId { get; set; } = "";
    }

    public sealed class RevisionDraft {
        [Description("The new quantity that satisfies the manager's comment")]
        public int Quantity { get; set; }
    }

    sealed class SupplierInfo {
        public SupplierInfo(string id, string name, decimal priceFactor, int deliveryDays, string rating) {
            Id = id;
            Name = name;
            PriceFactor = priceFactor;
            DeliveryDays = deliveryDays;
            Rating = rating;
        }
        public string Id { get; }
        public string Name { get; }
        public decimal PriceFactor { get; }
        public int DeliveryDays { get; }
        public string Rating { get; }
    }

    public sealed class CatalogItem {
        public CatalogItem(string category, string name, decimal unitPrice) {
            Category = category;
            Name = name;
            UnitPrice = unitPrice;
        }
        public string Category { get; }
        public string Name { get; }
        public decimal UnitPrice { get; }
    }

    public static class PurchaseCatalog {
        public const string Requester = "Emily Carter";
        public const string Manager = "Michael Reed";
        public const decimal AvailableBudget = 12400m;
        public const decimal ApprovalLimit = 5000m;
        public const decimal ManagerApprovesUpTo = 8000m;
        public const string ApprovedComment = "OK, go ahead.";
        public const string RejectedComment = "Too much for this quarter. Please keep it under $5,000.";
        public static readonly string[] CostCenters = { "Design", "Support", "Sales", "Marketing" };

        static readonly CatalogItem[] Items = {
            new CatalogItem("laptop", "Laptop 16\" (designer spec)", 1890m),
            new CatalogItem("chair", "Ergonomic office chair", 350m),
            new CatalogItem("tablet", "Tablet 11\" Pro", 1299m),
            new CatalogItem("monitor", "27\" monitor", 390m),
            new CatalogItem("desk", "Standing desk", 590m),
        };

        static readonly SupplierInfo[] Suppliers = {
            new SupplierInfo("techsupply", "TechSupply", 1m, 5, "4.8"),
            new SupplierInfo("officehub", "OfficeHub", 1.04m, 3, "4.6"),
            new SupplierInfo("compuworld", "CompuWorld", 0.94m, 24, "4.2"),
        };

        public static IReadOnlyList<string> SupplierIds { get; } = Suppliers.Select(supplier => supplier.Id).ToArray();

        public static string GetSupplierName(string supplierId) => Suppliers.First(supplier => supplier.Id == supplierId).Name;

        public static CatalogItem FindItem(string category) =>
            Items.FirstOrDefault(item => string.Equals(item.Category, category?.Trim(), StringComparison.OrdinalIgnoreCase));

        public static bool Contains(string itemName) =>
            Items.Any(item => string.Equals(item.Name, itemName?.Trim(), StringComparison.OrdinalIgnoreCase));

        public static string FindCostCenter(string name) =>
            CostCenters.FirstOrDefault(center => string.Equals(center, name?.Trim(), StringComparison.OrdinalIgnoreCase)) ?? CostCenters[0];

        
        public static SupplierOffer GetQuote(string supplierId, PurchaseRequest request, DateTime today) {
            SupplierInfo supplier = Suppliers.First(item => item.Id == supplierId);
            decimal unitPrice = Math.Round(request.UnitPrice * supplier.PriceFactor, 2);
            return new SupplierOffer {
                SupplierId = supplier.Id,
                Name = supplier.Name,
                UnitPrice = unitPrice,
                DeliveryDays = supplier.DeliveryDays,
                Rating = supplier.Rating,
                Total = unitPrice * request.Quantity,
                IsLate = today.Date.AddDays(supplier.DeliveryDays) > request.NeededBy.Date,
            };
        }

        
        public static SupplierOffer GetBestOffer(IEnumerable<SupplierOffer> offers) =>
            offers.Where(offer => !offer.IsLate).OrderBy(offer => offer.Total).FirstOrDefault()
            ?? offers.OrderBy(offer => offer.DeliveryDays).First();

        public static string GetOrderNumber(string requestId, DateTime today) =>
            "PO-" + today.Year.ToString(CultureInfo.InvariantCulture) + "-" + requestId.Substring(requestId.IndexOf('-') + 1);
    }

    public static class PurchaseFormat {
        static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("en-US");

        public static string Money(decimal value) => value.ToString(value == decimal.Truncate(value) ? "C0" : "C2", Culture);
        public static string Date(DateTime value) => value.ToString("MMM d, yyyy", Culture);
        public static string Time(DateTime value) => value.ToString("h:mm tt", Culture);
        public static string Countdown(TimeSpan value) {
            int seconds = Math.Max(0, (int)Math.Ceiling(value.TotalSeconds));
            return (seconds / 60).ToString(CultureInfo.InvariantCulture) + ":" + (seconds % 60).ToString("00", CultureInfo.InvariantCulture);
        }
    }
}
#endif
