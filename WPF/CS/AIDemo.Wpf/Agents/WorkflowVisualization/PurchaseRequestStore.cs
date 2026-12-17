#if NET
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using DevExpress.Data.Utils;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Agents.AI.Workflows.Checkpointing;

namespace AIDemo.Agents.WorkflowVisualization {
    
    
    public sealed class PurchaseRequestStore : ICheckpointStore<JsonElement> {
        static readonly JsonSerializerOptions FileOptions = new JsonSerializerOptions { WriteIndented = false };
        
        const int LastHistoryRequestNumber = 141;
        readonly object sync = new object();
        readonly string path;
        readonly StoreData data;

        sealed class StoreData {
            public int LastRequestNumber { get; set; } = LastHistoryRequestNumber;
            public List<PurchaseRequestRecord> Requests { get; set; } = new List<PurchaseRequestRecord>();
            public Dictionary<string, CheckpointEntry> Checkpoints { get; set; } = new Dictionary<string, CheckpointEntry>();
        }

        sealed class CheckpointEntry {
            public string CheckpointId { get; set; }
            public JsonElement Value { get; set; }
        }

        PurchaseRequestStore(string path) {
            this.path = path;
            data = Load(path) ?? CreateData();
            RemoveStaleData();
        }

        public static PurchaseRequestStore Default { get; } = new PurchaseRequestStore(GetDefaultPath());

        
        static string GetDefaultPath() {
            string folder = SafeEnvironment.LocalApplicationData;
            return string.IsNullOrEmpty(folder) ? null : Path.Combine(folder, "DevExpress", "AIDemo", "WorkflowVisualization.json");
        }

        
        public event EventHandler Changed;

        int responses;

        
        public bool IsResponding {
            get {
                lock(sync)
                    return responses > 0;
            }
        }

        
        public void BeginResponse() {
            lock(sync)
                responses++;
            RaiseChanged();
        }

        public void EndResponse() {
            lock(sync)
                responses--;
            RaiseChanged();
        }

        
        public bool HasDemoRequests {
            get {
                lock(sync)
                    return data.LastRequestNumber != LastHistoryRequestNumber;
            }
        }

        public IReadOnlyList<PurchaseRequestRecord> GetRequests() {
            lock(sync)
                return data.Requests.Select(request => request.Clone()).ToArray();
        }

        public PurchaseRequestRecord Find(string id) {
            if(id == null)
                return null;
            lock(sync)
                return data.Requests.FirstOrDefault(request => request.Id == id)?.Clone();
        }

        
        public string CreateRequest() {
            string id;
            lock(sync) {
                data.LastRequestNumber++;
                id = "PR-" + data.LastRequestNumber.ToString("0000");
                data.Requests.Add(new PurchaseRequestRecord {
                    Id = id,
                    RequestedBy = PurchaseCatalog.Requester,
                    Date = DateTime.Today,
                    Status = PurchaseRequestStatus.Draft,
                    LiveState = WorkflowLiveState.Running,
                });
                SaveUnsafe();
            }
            RaiseChanged();
            return id;
        }

        public void Update(string id, Action<PurchaseRequestRecord> update) {
            lock(sync) {
                PurchaseRequestRecord request = data.Requests.FirstOrDefault(item => item.Id == id);
                if(request == null)
                    return;
                update(request);
                SaveUnsafe();
            }
            RaiseChanged();
        }

        
        public bool DeliverDueReplies(DateTime utcNow) {
            bool delivered = false;
            lock(sync) {
                foreach(PurchaseRequestRecord request in data.Requests) {
                    if(!request.IsWaitingForManager || request.Approved != null || request.ReplyDueUtc > utcNow)
                        continue;
                    bool approved = (request.Total ?? 0) <= PurchaseCatalog.ManagerApprovesUpTo;
                    request.Approved = approved;
                    request.ManagerComment = approved ? PurchaseCatalog.ApprovedComment : PurchaseCatalog.RejectedComment;
                    request.Status = approved ? PurchaseRequestStatus.Approved : PurchaseRequestStatus.Rejected;
                    delivered = true;
                }
                if(delivered)
                    SaveUnsafe();
            }
            if(delivered)
                RaiseChanged();
            return delivered;
        }

        public bool HasPendingReplies() {
            lock(sync)
                return data.Requests.Any(request => request.IsWaitingForManager && request.Approved == null);
        }

        
        public void ReplyNow(string id) {
            Update(id, record => {
                if(record.IsWaitingForManager && record.Approved == null)
                    record.ReplyDueUtc = DateTime.UtcNow;
            });
            DeliverDueReplies(DateTime.UtcNow);
        }

        
        
        public void EndRun(string id) {
            Update(id, RemoveWorkflowUnsafe);
        }

        
        public void CancelRun(string id) {
            Update(id, CancelRunUnsafe);
        }

        void CancelRunUnsafe(PurchaseRequestRecord record) {
            RemoveWorkflowUnsafe(record);
            if(record.Status != PurchaseRequestStatus.Ordered)
                record.Status = PurchaseRequestStatus.Cancelled;
            
            record.IsReplyApplied = true;
        }

        void RemoveWorkflowUnsafe(PurchaseRequestRecord record) {
            record.LiveState = WorkflowLiveState.None;
            record.ChatHistory = null;
            if(record.SessionId != null)
                data.Checkpoints.Remove(record.SessionId);
        }

        
        public void Reset() {
            lock(sync) {
                StoreData initial = CreateData();
                data.LastRequestNumber = initial.LastRequestNumber;
                data.Requests = initial.Requests;
                data.Checkpoints.Clear();
                SaveUnsafe();
            }
            RaiseChanged();
        }

        
        ValueTask<CheckpointInfo> ICheckpointStore<JsonElement>.CreateCheckpointAsync(string sessionId, JsonElement value, CheckpointInfo parent) {
            var checkpoint = new CheckpointInfo(sessionId, Guid.NewGuid().ToString("N"));
            lock(sync) {
                data.Checkpoints[sessionId] = new CheckpointEntry { CheckpointId = checkpoint.CheckpointId, Value = value.Clone() };
                PurchaseRequestRecord request = data.Requests.FirstOrDefault(item => item.SessionId == sessionId);
                if(request != null)
                    request.CheckpointSize = value.GetRawText().Length;
                SaveUnsafe();
            }
            RaiseChanged();
            return new ValueTask<CheckpointInfo>(checkpoint);
        }

        ValueTask<JsonElement> ICheckpointStore<JsonElement>.RetrieveCheckpointAsync(string sessionId, CheckpointInfo key) {
            lock(sync) {
                if(!data.Checkpoints.TryGetValue(sessionId, out CheckpointEntry entry) || entry.CheckpointId != key.CheckpointId)
                    throw new KeyNotFoundException("Checkpoint '" + key.CheckpointId + "' was not found.");
                return new ValueTask<JsonElement>(entry.Value);
            }
        }

        ValueTask<IEnumerable<CheckpointInfo>> ICheckpointStore<JsonElement>.RetrieveIndexAsync(string sessionId, CheckpointInfo withParent) {
            lock(sync) {
                IEnumerable<CheckpointInfo> index = data.Checkpoints.TryGetValue(sessionId, out CheckpointEntry entry)
                    ? new[] { new CheckpointInfo(sessionId, entry.CheckpointId) }
                    : Array.Empty<CheckpointInfo>();
                return new ValueTask<IEnumerable<CheckpointInfo>>(index);
            }
        }

        void RaiseChanged() => Changed?.Invoke(this, EventArgs.Empty);

        void SaveUnsafe() {
            if(path == null)
                return;
            try {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                string tempPath = path + ".tmp";
                File.WriteAllText(tempPath, JsonSerializer.Serialize(data, FileOptions));
                if(File.Exists(path))
                    File.Replace(tempPath, path, null);
                else
                    File.Move(tempPath, path);
            }
            catch(Exception e) when(e is IOException || e is UnauthorizedAccessException) {
                
            }
        }

        static StoreData Load(string path) {
            try {
                return path != null && File.Exists(path) ? JsonSerializer.Deserialize<StoreData>(File.ReadAllText(path), FileOptions) : null;
            }
            catch(Exception e) when(e is IOException || e is JsonException || e is UnauthorizedAccessException) {
                
                return null;
            }
        }

        
        
        void RemoveStaleData() {
            var sessions = new HashSet<string>();
            foreach(PurchaseRequestRecord request in data.Requests) {
                if(request.LiveState == WorkflowLiveState.Running)
                    CancelRunUnsafe(request);
                if(request.CanOpen && request.SessionId != null)
                    sessions.Add(request.SessionId);
            }
            foreach(string sessionId in data.Checkpoints.Keys.ToArray()) {
                if(!sessions.Contains(sessionId))
                    data.Checkpoints.Remove(sessionId);
            }
        }

        static StoreData CreateData() {
            var result = new StoreData();
            result.Requests.Add(CreateHistoryRecord("PR-0137", "Docking station", 4, 916m, "Mike Brown", new DateTime(2026, 10, 2), PurchaseRequestStatus.Ordered));
            result.Requests.Add(CreateHistoryRecord("PR-0138", "Standing desk", 2, 1180m, "Lena Ortiz", new DateTime(2026, 10, 6), PurchaseRequestStatus.Ordered));
            result.Requests.Add(CreateHistoryRecord("PR-0139", "27\" monitor", 6, 2340m, "Emily Carter", new DateTime(2026, 10, 9), PurchaseRequestStatus.Ordered));
            result.Requests.Add(CreateHistoryRecord("PR-0140", "Conference camera", 1, 1450m, "Tom Hale", new DateTime(2026, 10, 14), PurchaseRequestStatus.Cancelled));
            result.Requests.Add(CreateHistoryRecord("PR-0141", "Office chair", 8, 2800m, "Mike Brown", new DateTime(2026, 10, 21), PurchaseRequestStatus.Ordered));
            return result;
        }

        static PurchaseRequestRecord CreateHistoryRecord(string id, string item, int quantity, decimal total, string requestedBy, DateTime date, string status) =>
            new PurchaseRequestRecord { Id = id, Item = item, Quantity = quantity, Total = total, RequestedBy = requestedBy, Date = date, Status = status };
    }
}
#endif
