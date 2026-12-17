Imports System.Windows
Imports DevExpress.Mvvm

Namespace MVVMDemo.Commands
    Public Class ChangeNotificationsViewModel
        Inherits ViewModelBase
        Private _SaveCommand As DevExpress.Mvvm.DelegateCommand

        Public Property SaveCommand As DelegateCommand
            Get
                Return _SaveCommand
            End Get
            Private Set(value As DelegateCommand)
                _SaveCommand = value
            End Set
        End Property

        Public Property CanExecuteSaveCommand As Boolean
            Get
                Return GetValue(Of Boolean)()
            End Get
            Set(value As Boolean)
#Region "!"
                If SetValue(value) Then SaveCommand.RaiseCanExecuteChanged()
#End Region
            End Set
        End Property

        Public Sub New()
            SaveCommand = New DelegateCommand(Sub() MessageBox.Show("Action: Save"), Function() CanExecuteSaveCommand, useCommandManager:=False)

            CanExecuteSaveCommand = True
        End Sub
    End Class
End Namespace
