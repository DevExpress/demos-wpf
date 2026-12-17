using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using DevExpress.AIIntegration.Agents;
using DevExpress.AIIntegration.Chat;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace AIDemo.Agents {
    
    
    
    public sealed class AgentSessionResponseProvider : IChatResponseProvider {
        readonly AIAgent agent;
        readonly Lazy<Task<IChatResponseProvider>> sessionProvider;

        public AgentSessionResponseProvider(AIAgent agent) {
            this.agent = agent ?? throw new ArgumentNullException(nameof(agent));
            sessionProvider = new Lazy<Task<IChatResponseProvider>>(CreateSessionProviderAsync);
        }

        async Task<IChatResponseProvider> CreateSessionProviderAsync() {
            var session = await agent.CreateSessionAsync().ConfigureAwait(false);
            return agent.AsIChatResponseProvider(session);
        }

        public async IAsyncEnumerable<ChatResponseUpdate> GetResponseAsync(IEnumerable<ChatMessage> messages, bool useStreaming = true, string conversationId = null,
            [EnumeratorCancellation] CancellationToken cancellationToken = default) {
            var provider = await sessionProvider.Value.ConfigureAwait(false);
            await foreach(var update in provider.GetResponseAsync(messages, useStreaming, conversationId, cancellationToken).ConfigureAwait(false))
                yield return update;
        }
    }
}
