Imports System
Imports System.Windows.Markup

Namespace PivotGridDemo
    Public Class Int32Extension
        Inherits MarkupExtension
        Private ReadOnly value As Integer
        Public Sub New(value As Integer)
            Me.value = value
        End Sub
        Public Overrides Function ProvideValue(serviceProvider As IServiceProvider) As Object
            Return value
        End Function
    End Class
End Namespace
