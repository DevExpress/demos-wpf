Imports DevExpress.Mvvm
Imports System.Windows

Namespace MVVMDemo.DXCommandDemo
    Public Class CommandParameterViewModel
        Inherits BindableBase
        Public Property FileName As String
            Get
                Return GetValue(Of String)()
            End Get
            Set(value As String)
                SetValue(value)
            End Set
        End Property

        Public Sub Open(fileName As String)
            MessageBox.Show(String.Format("Action: Open {0}", fileName))
        End Sub
        Public Function CanOpen(fileName As String) As Boolean
            Return Not String.IsNullOrEmpty(fileName)
        End Function
    End Class
End Namespace
