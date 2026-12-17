
Namespace GridDemo
    Public Class PrintTemplatesViewModel
        Inherits PrintViewModelBase
        Public Property Mode As PrintTemplatesMode
            Get
                Return GetProperty(Function() Me.Mode)
            End Get
            Set(value As PrintTemplatesMode)
                SetProperty(Function() Mode, value)
            End Set
        End Property

        Public Overrides Sub ReOpenPreviewTabs()
            Mode = PrintTemplatesMode.Default
            MyBase.ReOpenPreviewTabs()
            Mode = PrintTemplatesMode.MailMerge
            MyBase.ShowPreviewInNewTab()
            Mode = PrintTemplatesMode.Detail
            MyBase.ShowPreviewInNewTab()
        End Sub

        Protected Overrides Function GetTitle() As String
            Return Mode.ToString() & " Print Preview"
        End Function
    End Class
    Public Enum PrintTemplatesMode
        Detail
        MailMerge
        [Default]
    End Enum
End Namespace
