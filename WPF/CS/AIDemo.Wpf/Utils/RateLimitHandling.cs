using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using DevExpress.Mvvm;
using DevExpress.Xpf.DemoBase;

namespace AIDemo {
    
    class PromoteHttpStatusErrorsPipelineTransport : HttpClientPipelineTransport {
        protected override void OnReceivedResponse(PipelineMessage message, HttpResponseMessage httpResponse) {
            
            if(!httpResponse.IsSuccessStatusCode && (int)httpResponse.StatusCode != 429)
                throw new HttpRequestException("HTTP request failed with status code: " + httpResponse.StatusCode);
            base.OnReceivedResponse(message, httpResponse);
        }
    }

    class RateLimitRetryPolicy : ClientRetryPolicy {
        sealed class TryCountKey { }
        sealed class AlreadyWaitedKey { }

        
        protected override ValueTask<bool> ShouldRetryAsync(PipelineMessage message, Exception exception) {
            return new ValueTask<bool>(ShouldRetryCoreAsync(message, exception));
        }
        async Task<bool> ShouldRetryCoreAsync(PipelineMessage message, Exception exception) {
            if(!await base.ShouldRetryAsync(message, exception))
                return false;
            if(message.Response == null || message.Response.Status != 429)
                return true;
            
            TimeSpan delay = base.GetNextDelay(message, NextTryCount(message));
            if(!await RateLimitMessage.TryWaitAsync(delay, message.CancellationToken))
                throw new OperationCanceledException("The request was canceled by the user.");
            message.SetProperty(typeof(AlreadyWaitedKey), true);
            return true;
        }
        protected override TimeSpan GetNextDelay(PipelineMessage message, int tryCount) {
            if(message.TryGetProperty(typeof(AlreadyWaitedKey), out object waited) && (bool)waited) {
                message.SetProperty(typeof(AlreadyWaitedKey), false);
                return TimeSpan.Zero;
            }
            return base.GetNextDelay(message, tryCount);
        }
        static int NextTryCount(PipelineMessage message) {
            int tryCount = message.TryGetProperty(typeof(TryCountKey), out object value) ? (int)value + 1 : 1;
            message.SetProperty(typeof(TryCountKey), tryCount);
            return tryCount;
        }
    }

    static class RateLimitMessage {
        static readonly List<TaskCompletionSource<bool>> pendingRequests = new List<TaskCompletionSource<bool>>();
        static DemoShellMessage message;
        static DateTime retryTime;

        public static DemoShellWindow Owner { get; set; }

        public static async Task<bool> TryWaitAsync(TimeSpan delay, CancellationToken cancellationToken) {
            var owner = Owner;
            var request = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            if(owner == null || !TryInvoke(owner, () => AddRequest(owner, request, DateTime.UtcNow + delay))) {
                await Task.Delay(delay, cancellationToken);
                return true;
            }
            try {
                var delayTask = Task.Delay(delay, cancellationToken);
                if(await Task.WhenAny(request.Task, delayTask) == request.Task)
                    return request.Task.Result;
                await delayTask;
                return true;
            }
            finally {
                TryInvoke(owner, () => RemoveRequest(owner, request));
            }
        }
        static bool TryInvoke(DemoShellWindow owner, Action action) {
            var dispatcher = owner.Dispatcher;
            if(dispatcher.HasShutdownStarted)
                return false;
            if(dispatcher.CheckAccess()) {
                action();
                return true;
            }
            dispatcher.BeginInvoke(action);
            return true;
        }
        static void AddRequest(DemoShellWindow owner, TaskCompletionSource<bool> request, DateTime requestRetryTime) {
            pendingRequests.Add(request);
            if(IsShown(owner) && requestRetryTime <= retryTime.AddSeconds(1))
                return;
            retryTime = requestRetryTime;
            Show(owner);
        }
        static void RemoveRequest(DemoShellWindow owner, TaskCompletionSource<bool> request) {
            pendingRequests.Remove(request);
            if(pendingRequests.Count == 0)
                Close(owner);
        }
        
        static bool IsShown(DemoShellWindow owner) {
            return message != null && owner.IsMessageShown(message);
        }
        static void Show(DemoShellWindow owner) {
            Close(owner);
            int seconds = Math.Max(1, (int)Math.Ceiling((retryTime - DateTime.UtcNow).TotalSeconds));
            string retryIn = seconds == 1 ? "in 1 second" : $"in {seconds} seconds";
            message = new DemoShellMessage(
                $"You have reached the demo request limit. Your request will be retried automatically {retryIn}.",
                DemoShellMessageKind.Warning) {
                LinkText = "Cancel request",
                LinkCommand = new DelegateCommand(() => CancelRequests(owner))
            };
            owner.ShowMessage(message);
        }
        static void Close(DemoShellWindow owner) {
            if(IsShown(owner))
                owner.CloseMessage(message);
            message = null;
        }
        static void CancelRequests(DemoShellWindow owner) {
            foreach(var request in pendingRequests.ToArray())
                request.TrySetResult(false);
            pendingRequests.Clear();
            Close(owner);
        }
    }
}
