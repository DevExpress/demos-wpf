Imports OpenAI
Imports DevExpress.AI.Demos
Imports DevExpress.AIIntegration
Imports Microsoft.Extensions.AI

Namespace ReportWpfDemo.AIOperations
    Public Module AIServicesRegistration
        Private isRegistered As Boolean
        Public Sub RegisterIfNeeded()
            If isRegistered Then Return
            isRegistered = True
            Dim azureOpenAIClient As OpenAIClient = CreateClient(New PromoteHttpStatusErrorsPipelineTransport())
            Dim chatClient As IChatClient = azureOpenAIClient.GetResponsesClient().AsIChatClient("demo")
            Dim container = AIExtensionsContainerDesktop.Default
            container.RegisterChatClient(chatClient)
            container.RegisterAIExceptionHandler(New AIExceptionHandler())
        End Sub
    End Module
End Namespace
