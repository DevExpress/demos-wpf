using System;
using System.Linq;
using System.Threading.Tasks;
using AGUI.Abstractions;
using AIDemo.Agents;
using AIDemo.Agents.AGUIHITL;
using AIDemo.Agents.AGUIServerTools;
using AIDemo.Agents.AGUIToolRendering;
using AIDemo.Services.AGUIHITL;
using AIDemo.Services.AGUIServerTools;
using AIDemo.Services.AGUIToolRendering;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using JsonOptions = Microsoft.AspNetCore.Http.Json.JsonOptions;

namespace AIDemo.Services {
    
    
    public sealed class AGUIHost : IAsyncDisposable, IDisposable {
        const string WeatherAgentName = "WeatherAgent";
        const string OrdersAgentName = "OrdersAgent";
        const string HITLAgentName = "HITLAgent";

        const string WeatherAgentPath = "/api/chat/weather-agent";
        const string OrdersAgentPath = "/api/chat/orders-agent";
        const string HITLAgentPath = "/api/chat/hitl-agent";

        WebApplication app;
        string baseUrl;

        AGUIHost() { }

        public string BaseUrl => baseUrl;

        public static async Task<AGUIHost> StartAsync(IChatClient chatClient) {
            var host = new AGUIHost();

            var builder = WebApplication.CreateBuilder();
            builder.Services.AddSingleton<IChatClient>(new NonDisposingChatClient(chatClient));
            builder.Services.AddAGUIServer();
            
            
            builder.Services.Configure<JsonOptions>(options => AGUIJsonUtilities.RegisterInterruptContentTypes(options.SerializerOptions));

            builder.Services.AddSingleton<AGUIToolRenderingWeatherService>();
            builder.Services.AddSingleton<AGUIToolRenderingFunctions>();
            var weatherAgent = builder.Services.AddAIAgent(WeatherAgentName, (provider, name) => {
                var weatherTools = provider.GetRequiredService<AGUIToolRenderingFunctions>();
                return new AgentFactory(provider.GetRequiredService<IChatClient>()).CreateWeatherAgent(weatherTools.GetWeatherTool(), name);
            });

            builder.Services.AddMemoryCache();
            builder.Services.AddSingleton<IAGUIServerToolsOrderDataProvider, AGUIServerToolsOrderDataProvider>();
            builder.Services.AddSingleton<IAGUIServerToolsOrderRepository, AGUIServerToolsOrderRepository>();
            builder.Services.AddSingleton<AGUIServerToolsFunctions>();
            var ordersAgent = builder.Services.AddAIAgent(OrdersAgentName, (provider, name) => {
                var ordersTools = provider.GetRequiredService<AGUIServerToolsFunctions>();
                return new AgentFactory(provider.GetRequiredService<IChatClient>()).CreateOrdersAgent(ordersTools.GetOrdersTools(), name);
            });

            builder.Services.AddSingleton<AGUIHITLRepository>();
            var hitlAgent = builder.Services.AddAIAgent(HITLAgentName, (provider, name) => {
                
                
                var workflowClient = new AGUIHITLServerSideChatClient(provider.GetRequiredService<AGUIHITLRepository>(), provider.GetRequiredService<IChatClient>());
                return workflowClient.AsAIAgent(new ChatClientAgentOptions {
                    Name = name,
                    UseProvidedChatClientAsIs = true
                });
            });

            builder.WebHost.UseUrls("http://127.0.0.1:0");

            host.app = builder.Build();
            host.app.MapAGUIServer(weatherAgent, WeatherAgentPath);
            host.app.MapAGUIServer(ordersAgent, OrdersAgentPath);
            host.app.MapAGUIServer(hitlAgent, HITLAgentPath);

            await host.app.StartAsync().ConfigureAwait(false);

            var server = host.app.Services.GetRequiredService<IServer>();
            var addressesFeature = server.Features.Get<IServerAddressesFeature>();
            host.baseUrl = addressesFeature?.Addresses.FirstOrDefault()?.TrimEnd('/') ?? "http://localhost:5099";

            return host;
        }

        public string GetWeatherAgentEndpoint() => baseUrl + WeatherAgentPath;
        public string GetOrdersAgentEndpoint() => baseUrl + OrdersAgentPath;
        public string GetHITLAgentEndpoint() => baseUrl + HITLAgentPath;

        bool disposed;
        public void Dispose() {
            if(disposed) return;
            (app as IDisposable)?.Dispose();
            disposed = true;
        }
        public async ValueTask DisposeAsync() {
            if(disposed) return;
            if(app != null)
                await app.DisposeAsync().ConfigureAwait(false);
            disposed = true;
        }

        
        
        sealed class NonDisposingChatClient : DelegatingChatClient {
            public NonDisposingChatClient(IChatClient innerClient) : base(innerClient) { }

            protected override void Dispose(bool disposing) { }
        }
    }
}
