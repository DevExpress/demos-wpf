using AIDemo.Models;
using AIDemo.Services.AGUIHITL;
using DevExpress.Blazor;
using Microsoft.AspNetCore.Components;

namespace AIDemo {
    public partial class AGUIHITLOrderCard : ComponentBase {
        [Parameter] public string CssClass { get; set; } = "dx-hitl-card";
        [Parameter] public string Title { get; set; } = "";
        [Parameter] public PurchaseOrder PurchaseOrder { get; set; }
        [Parameter] public bool? Approved { get; set; }
        [Parameter] public RenderFragment ChildContent { get; set; }

        bool IsWithinBudget => PurchaseOrder.Total <= AGUIHITLRepository.Budget;

        string GetCheckIconCssClass() {
            var cssClass = "dx-hitl-check-icon d-flex align-items-center justify-content-center";
            return IsWithinBudget ? cssClass : cssClass + " dx-hitl-check-icon-rejected";
        }

        string GetBudgetText() {
            return IsWithinBudget
                ? $"{AGUISharedTemplateHelper.FormatCurrency(AGUIHITLRepository.Budget - PurchaseOrder.Total)} remaining this quarter."
                : $"{AGUISharedTemplateHelper.FormatCurrency(PurchaseOrder.Total - AGUIHITLRepository.Budget)} over the quarterly budget.";
        }

        void OnEditModelSaving(GridEditModelSavingEventArgs args) {
            var item = (PurchaseOrderLine)args.DataItem;
            var editModel = (PurchaseOrderLine)args.EditModel;
            item.Quantity = editModel.Quantity;
        }
    }
}
