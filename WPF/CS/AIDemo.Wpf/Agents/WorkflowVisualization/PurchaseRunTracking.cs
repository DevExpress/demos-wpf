#if NET
using DevExpress.AIIntegration.Agents.Workflows;

namespace AIDemo.Agents.WorkflowVisualization {
    
    
    
    public static class PurchaseRunTracking {
        public static void Apply(PurchaseRequestStore store, WorkflowRunUpdatedArgs args) {
            PurchaseRequestRecord record = store.Find(PurchaseApprovalWorkflow.GetRequestId(args.Run));
            if(record == null)
                return;
            if(!args.IsFinal) {
                
                if(record.LiveState != WorkflowLiveState.Running || record.SessionId != args.SessionId) {
                    store.Update(record.Id, item => {
                        item.LiveState = WorkflowLiveState.Running;
                        item.SessionId = args.SessionId;
                    });
                }
                return;
            }
            switch(args.Run.Status) {
                case WorkflowStatus.WaitingForInput:
                    
                    store.Update(record.Id, item => item.LiveState = item.IsWaitingForManager ? WorkflowLiveState.None : WorkflowLiveState.WaitingForInput);
                    break;
                case WorkflowStatus.Completed:
                    store.EndRun(record.Id);
                    break;
                default:
                    
                    store.CancelRun(record.Id);
                    break;
            }
        }
    }
}
#endif
