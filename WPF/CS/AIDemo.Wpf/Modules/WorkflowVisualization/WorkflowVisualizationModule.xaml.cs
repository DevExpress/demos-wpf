#if NET
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using AIDemo.Agents.WorkflowVisualization;
using DevExpress.AIIntegration.Agents.Workflows;
using DevExpress.AIIntegration.Blazor.Chat;
using DevExpress.AIIntegration.Blazor.Chat.WebView;
using DevExpress.AIIntegration.Wpf.Chat;
using DevExpress.Xpf.Grid;

namespace AIDemo {
    [DevExpress.Xpf.DemoBase.CodeFile("Modules/WorkflowVisualization/WorkflowVisualizationModule.xaml")]
    [DevExpress.Xpf.DemoBase.CodeFile("Modules/WorkflowVisualization/WorkflowVisualizationModule.xaml.(cs)")]
    [DevExpress.Xpf.DemoBase.CodeFile("Modules/WorkflowVisualization/PurchaseRequestRow.cs")]
    [DevExpress.Xpf.DemoBase.CodeFile("Agents/WorkflowVisualization/PurchaseApprovalWorkflow.cs")]
    [DevExpress.Xpf.DemoBase.CodeFile("Agents/WorkflowVisualization/PurchaseApprovalModels.cs")]
    [DevExpress.Xpf.DemoBase.CodeFile("Agents/WorkflowVisualization/PurchaseRequestRecord.cs")]
    [DevExpress.Xpf.DemoBase.CodeFile("Agents/WorkflowVisualization/PurchaseRequestStore.cs")]
    [DevExpress.Xpf.DemoBase.CodeFile("Agents/WorkflowVisualization/PurchaseRunTracking.cs")]
    [DevExpress.Xpf.DemoBase.CodeFile("Modules/WorkflowVisualization/PurchaseAssistant.cs")]
    [DevExpress.Xpf.DemoBase.CodeFile("Modules/WorkflowVisualization/PurchaseChatHistory.cs")]
    [DevExpress.Xpf.DemoBase.CodeFile("Modules/WorkflowVisualization/PurchaseMessageTemplate.razor")]
    [DevExpress.Xpf.DemoBase.CodeFile("Modules/WorkflowVisualization/PurchaseWorkflowView.razor")]
    public partial class WorkflowVisualizationModule : IWorkflowVisualizationHost {
        public const string ServiceKey = nameof(WorkflowVisualizationModule);

        readonly PurchaseRequestStore store = PurchaseRequestStore.Default;
        readonly WorkflowVisualizationContext state;
        readonly ObservableCollection<PurchaseRequestRow> rows = new ObservableCollection<PurchaseRequestRow>();
        readonly DispatcherTimer replyTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        string currentRequestId;
        
        string pendingRequestId;
        bool isChatInitialized;
        bool isCleared;

        public WorkflowVisualizationModule() {
            InitializeComponent();
            MainWindow.CommonRibbon.ChatControl = aiChatControl;
            state = new WorkflowVisualizationContext(this, store);

            aiChatControl.ChatResponseProviderServiceKey = ServiceKey;
            aiChatControl.MessageContentTemplate = message => builder => {
                builder.OpenComponent<PurchaseMessageTemplate>(0);
                builder.AddAttribute(1, nameof(PurchaseMessageTemplate.Message), message);
                builder.AddAttribute(2, nameof(PurchaseMessageTemplate.State), state);
                builder.CloseComponent();
            };
            aiChatControl.EmptyStateTemplate = builder => {
                builder.OpenComponent<PurchaseStartView>(0);
                builder.AddAttribute(1, nameof(PurchaseStartView.State), state);
                builder.CloseComponent();
            };
            aiChatControl.ResponseReceived += OnResponseReceived;
            aiChatControl.Initialized += OnChatInitialized;

            gridControl.ItemsSource = rows;
            store.Changed += OnStoreChanged;
            RefreshRequests();
            replyTimer.Tick += OnReplyTimerTick;
            replyTimer.Start();
        }

        protected override void Clear() {
            
            
            aiChatControl.CancelRequest();
            isCleared = true;
            store.Changed -= OnStoreChanged;
            replyTimer.Tick -= OnReplyTimerTick;
            replyTimer.Stop();
            aiChatControl.ResponseReceived -= OnResponseReceived;
            aiChatControl.Initialized -= OnChatInitialized;
            base.Clear();
        }

        #region Commands of the chat templates
        
        public void SendRequest(string text) {
            RunOnUIThread(async () => await aiChatControl.SendMessageAsync(text));
        }

        
        public void StartAnotherRequest() {
            RunOnUIThread(aiChatControl.ClearMessages);
        }

        
        
        
        
        public void OpenRequest(string requestId) {
            RunOnUIThread(() => {
                if(!isChatInitialized) {
                    pendingRequestId = requestId;
                    return;
                }
                PurchaseRequestRecord record = store.Find(requestId);
                if(record == null || !record.CanOpen || store.IsResponding)
                    return;
                currentRequestId = requestId;
                aiChatControl.LoadMessages(PurchaseChatHistory.Load(record.ChatHistory));
                state.SetRestored(requestId, record.SavedAt);
                RefreshRequests();
            });
        }

        
        
        public void ResetDemoData() {
            RunOnUIThread(() => {
                if(store.IsResponding)
                    return;
                store.Reset();
            });
        }

        public void OnChatCleared() {
            RunOnUIThread(() => {
                currentRequestId = null;
                state.ClearRestored();
                RefreshRequests();
            });
        }
        #endregion

        
        void RunOnUIThread(Action action) {
            Action actionIfNotCleared = () => {
                if(!isCleared)
                    action();
            };
            if(Dispatcher.CheckAccess())
                actionIfNotCleared();
            else
                Dispatcher.BeginInvoke(actionIfNotCleared);
        }

        
        void RefreshRequests() {
            if(isCleared)
                return;
            List<PurchaseRequestRecord> records = store.GetRequests().ToList();
            bool isResponding = store.IsResponding;
            bool sameRequests = records.Count == rows.Count && records.Select(record => record.Id).SequenceEqual(rows.Select(row => row.Id));
            if(sameRequests) {
                for(int i = 0; i < records.Count; i++)
                    rows[i].Update(records[i], records[i].Id == currentRequestId, isResponding);
                return;
            }
            rows.Clear();
            foreach(PurchaseRequestRecord record in records)
                rows.Add(new PurchaseRequestRow(record, record.Id == currentRequestId, isResponding));
        }

        
        
        void OnResponseReceived(object sender, AIChatControlResponseReceivedEventArgs e) {
            List<BlazorChatMessage> messages = aiChatControl.SaveMessages().ToList();
            WorkflowRun run = PurchaseChatHistory.GetLatestRun(messages);
            string requestId = run != null ? PurchaseApprovalWorkflow.GetRequestId(run) : null;
            if(requestId == null)
                return;
            currentRequestId = requestId;
            if(run.Status == WorkflowStatus.WaitingForInput) {
                string history = PurchaseChatHistory.Save(messages);
                store.Update(requestId, record => {
                    record.ChatHistory = history;
                    record.SavedAt = DateTime.Now;
                });
            }
            
            else if(run.Status == WorkflowStatus.Completed && store.Find(requestId)?.Status == PurchaseRequestStatus.Cancelled)
                StartAnotherRequest();
            RefreshRequests();
        }

        void OnChatInitialized(object sender, AIChatControlInitializedEventArgs e) {
            RunOnUIThread(() => {
                isChatInitialized = true;
                string requestId = pendingRequestId;
                pendingRequestId = null;
                if(requestId != null)
                    OpenRequest(requestId);
            });
        }

        void OnStoreChanged(object sender, EventArgs e) {
            RunOnUIThread(RefreshRequests);
            state.RaiseChanged();
        }

        void OnReplyTimerTick(object sender, EventArgs e) {
            
            if(store.DeliverDueReplies(DateTime.UtcNow))
                return;
            
            if(store.HasPendingReplies()) {
                foreach(PurchaseRequestRow row in rows)
                    row.Refresh();
                state.RaiseChanged();
            }
        }

        void OnOpenLinkClick(object sender, RoutedEventArgs e) {
            if(((FrameworkElement)sender).DataContext is EditGridCellData cellData && cellData.Row is PurchaseRequestRow row && row.CanOpen)
                OpenRequest(row.Id);
        }

        
        
        void OnGridPreviewKeyDown(object sender, KeyEventArgs e) {
            if(e.Key != Key.Enter || e.OriginalSource is System.Windows.Controls.Primitives.ButtonBase)
                return;
            if(gridControl.CurrentItem is PurchaseRequestRow row && row.LinkText != null && row.CanOpen) {
                OpenRequest(row.Id);
                e.Handled = true;
            }
        }
    }
}
#endif
