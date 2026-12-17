Imports System
Imports System.ClientModel
Imports System.ClientModel.Primitives
Imports DevExpress.Data.Utils
Imports OpenAI

Namespace DevExpress.AI.Demos
    Friend Module AzureOpenAIConnection
        Public Const EndpointVariableName As String = "AZURE_OPENAI_ENDPOINT"
        Public Const ApiKeyVariableName As String = "AZURE_OPENAI_API_KEY"
        Const V1Path As String = "/openai/v1"
        Private ReadOnly Property Endpoint As String
            Get
                Dim url = GetEnvironmentValueOrDefault(EndpointVariableName, "https://api.devexpress.com/demo-openai").TrimEnd("/"c)
                If url.EndsWith(V1Path, StringComparison.OrdinalIgnoreCase) Then url = url.Substring(0, url.Length - V1Path.Length)
                Return url
            End Get
        End Property
        Private ReadOnly Property ApiKey As String
            Get
                Return GetEnvironmentValueOrDefault(ApiKeyVariableName, "DEMO")
            End Get
        End Property
        Public Function CreateClient(transport As PipelineTransport, Optional retryPolicy As PipelinePolicy = Nothing) As OpenAIClient
            Return New OpenAIClient(New ApiKeyCredential(ApiKey), New OpenAIClientOptions() With {
                .Endpoint = New Uri(Endpoint & V1Path),
                .Transport = transport,
                .RetryPolicy = retryPolicy
            })
        End Function
        Public Sub ExportToProcessEnvironment()
            SafeEnvironment.SetEnvironmentVariable(EndpointVariableName, Endpoint, EnvironmentVariableTarget.Process)
            SafeEnvironment.SetEnvironmentVariable(ApiKeyVariableName, ApiKey, EnvironmentVariableTarget.Process)
        End Sub
        Private Function GetEnvironmentValueOrDefault(variableName As String, defaultValue As String) As String
            Dim value = SafeEnvironment.GetEnvironmentVariable(variableName, EnvironmentVariableTarget.User)
            Return If(String.IsNullOrEmpty(value), defaultValue, value)
        End Function
    End Module
End Namespace
