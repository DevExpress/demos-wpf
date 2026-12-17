
Namespace GridDemo
    Public Class PrintCardViewViewModel
        Inherits PrintViewModelBase
        Public Property UseCustomPrintStyles As Boolean
            Get
                Return GetProperty(Function() Me.UseCustomPrintStyles)
            End Get
            Set(value As Boolean)
                SetProperty(Function() UseCustomPrintStyles, value)
            End Set
        End Property

        Public Overrides Sub ReOpenPreviewTabs()
            MyBase.ReOpenPreviewTabs()
            UseCustomPrintStyles = True
            MyBase.ShowPreviewInNewTab()
            UseCustomPrintStyles = False
        End Sub

        Protected Overrides Function GetTitle() As String
            Return If(UseCustomPrintStyles, "Uniform Cards Size", "Default") & " Style Print Preview"
        End Function
    End Class
End Namespace
