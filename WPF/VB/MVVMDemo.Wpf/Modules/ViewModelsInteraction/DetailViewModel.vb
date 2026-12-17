Imports DevExpress.Mvvm

Namespace MVVMDemo.ViewModelsInteraction
    Public Class DetailViewModel
        Inherits ViewModelBase
        Public Property DetailInfo As String
            Get
                Return GetValue(Of String)()
            End Get
            Set(value As String)
                SetValue(value)
            End Set
        End Property

        Protected Overrides Sub OnParameterChanged(parameter As Object)
            MyBase.OnParameterChanged(parameter)
            DetailInfo = String.Format("Detail for {0} item", parameter)
        End Sub
    End Class
End Namespace
