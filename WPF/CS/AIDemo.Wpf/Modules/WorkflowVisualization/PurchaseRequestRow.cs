#if NET
using System;
using System.Windows.Media;
using AIDemo.Agents.WorkflowVisualization;
using DevExpress.Mvvm;

namespace AIDemo {
    
    public sealed class PurchaseRequestRow : BindableBase {
        
        const string InProgressIcon = "";
        const string WaitingForEmployeeIcon = "";
        const string WaitingForManagerIcon = "";
        const string ApprovedIcon = "";
        const string RejectedIcon = "";
        const string OrderedIcon = "";
        const string CancelledIcon = "";

        
        static readonly Color SuccessColor = Color.FromRgb(0x10, 0x7C, 0x10);
        static readonly Color DangerColor = Color.FromRgb(0xC5, 0x0F, 0x1F);
        static readonly Color WarningColor = Color.FromRgb(0xAD, 0x41, 0x00);
        static readonly Color QuestionColor = Color.FromRgb(0x0F, 0x6C, 0xBD);
        static readonly Brush SuccessBrush = CreateBrush(SuccessColor);
        static readonly Brush DangerBrush = CreateBrush(DangerColor);
        static readonly Brush WarningBrush = CreateBrush(WarningColor);
        static readonly Brush QuestionBrush = CreateBrush(QuestionColor);
        static readonly Brush DisabledBrush = CreateBrush(Color.FromRgb(0x8A, 0x88, 0x86));
        static readonly Brush DangerRowBrush = CreateBrush(Color.FromArgb(26, DangerColor.R, DangerColor.G, DangerColor.B));
        static readonly Brush SuccessRowBrush = CreateBrush(Color.FromArgb(26, SuccessColor.R, SuccessColor.G, SuccessColor.B));
        static readonly Brush WarningRowBrush = CreateBrush(Color.FromArgb(26, WarningColor.R, WarningColor.G, WarningColor.B));
        static readonly Brush QuestionRowBrush = CreateBrush(Color.FromArgb(26, QuestionColor.R, QuestionColor.G, QuestionColor.B));

        static readonly string[] AllProperties = {
            nameof(Id), nameof(Item), nameof(Quantity), nameof(Total), nameof(RequestedBy), nameof(Date), nameof(Status),
            nameof(StatusIcon), nameof(StatusBrush), nameof(Workflow), nameof(LinkText), nameof(LinkBrush), nameof(CanOpen), nameof(RowBrush)
        };

        PurchaseRequestRecord record;
        bool isCurrent;
        bool isResponding;

        public PurchaseRequestRow(PurchaseRequestRecord record, bool isCurrent, bool isResponding) {
            this.record = record;
            this.isCurrent = isCurrent;
            this.isResponding = isResponding;
        }

        public string Id => record.Id;
        public string Item => record.Item;
        public int? Quantity => record.Quantity;
        public decimal? Total => record.Total;
        public string RequestedBy => record.RequestedBy;
        public DateTime Date => record.Date;
        public string Status => record.Status;

        public string StatusIcon {
            get {
                if(record.LiveState == WorkflowLiveState.Running)
                    return InProgressIcon;
                if(record.Status == PurchaseRequestStatus.Rejected)
                    return RejectedIcon;
                if(record.Status == PurchaseRequestStatus.Approved)
                    return ApprovedIcon;
                if(record.IsWaitingForEmployee)
                    return WaitingForEmployeeIcon;
                switch(record.Status) {
                    case PurchaseRequestStatus.Ordered:
                        return OrderedIcon;
                    case PurchaseRequestStatus.WaitingForApproval:
                        return WaitingForManagerIcon;
                    case PurchaseRequestStatus.Cancelled:
                        return CancelledIcon;
                    default:
                        return InProgressIcon;
                }
            }
        }

        public Brush StatusBrush {
            get {
                if(record.LiveState == WorkflowLiveState.Running)
                    return QuestionBrush;
                if(record.Status == PurchaseRequestStatus.Rejected)
                    return DangerBrush;
                if(record.Status == PurchaseRequestStatus.Approved)
                    return SuccessBrush;
                if(record.IsWaitingForEmployee)
                    return WarningBrush;
                switch(record.Status) {
                    case PurchaseRequestStatus.Ordered:
                        return SuccessBrush;
                    case PurchaseRequestStatus.Cancelled:
                        return DangerBrush;
                    default:
                        return QuestionBrush;
                }
            }
        }

        public string Workflow {
            get {
                if(record.LiveState == WorkflowLiveState.Running)
                    return "Running…";
                if(record.IsWaitingForEmployee) {
                    if(record.Status == PurchaseRequestStatus.Approved || record.Status == PurchaseRequestStatus.Rejected)
                        return record.Status + ". Waiting for your input";
                    return "Waiting for your input";
                }
                if(record.IsWaitingForManager)
                    return $"Approval pending ({PurchaseFormat.Countdown(record.ReplyDueUtc.Value - DateTime.UtcNow)})";
                if(record.Status == PurchaseRequestStatus.Ordered)
                    return "Completed";
                return "—";
            }
        }

        
        public string LinkText => record.CanOpen && !isCurrent && record.LiveState != WorkflowLiveState.Running ? "Open" : null;
        
        public bool CanOpen => !isResponding;
        public Brush LinkBrush => isResponding ? DisabledBrush : QuestionBrush;

        public Brush RowBrush {
            get {
                if(record.LiveState == WorkflowLiveState.Running)
                    return null;
                if(record.Status == PurchaseRequestStatus.Rejected)
                    return DangerRowBrush;
                if(record.Status == PurchaseRequestStatus.Approved)
                    return SuccessRowBrush;
                if(record.IsWaitingForEmployee)
                    return WarningRowBrush;
                if(record.Status == PurchaseRequestStatus.WaitingForApproval)
                    return QuestionRowBrush;
                return null;
            }
        }

        public void Update(PurchaseRequestRecord record, bool isCurrent, bool isResponding) {
            this.record = record;
            this.isCurrent = isCurrent;
            this.isResponding = isResponding;
            RaisePropertiesChanged(AllProperties);
        }

        
        public void Refresh() {
            RaisePropertiesChanged(nameof(Workflow));
        }

        static Brush CreateBrush(Color color) {
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }
    }
}
#endif
