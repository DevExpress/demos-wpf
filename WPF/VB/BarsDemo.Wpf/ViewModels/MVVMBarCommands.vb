Imports DevExpress.Mvvm.DataAnnotations
Imports DevExpress.Mvvm.POCO
Imports System
Imports System.Collections.ObjectModel
Imports System.Windows.Media
Imports DevExpress.Mvvm
Imports DevExpress.Xpf.Core

Namespace BarsDemo
    <POCOViewModel>
    Public Class BarButtonInfo
        Private action As Action
        Public Overridable Property Caption As String
        Public Overridable Property SmallGlyph As ImageSource
        <Command>
        Public Sub ExecuteAction()
            If action IsNot Nothing Then
                action()
            End If
        End Sub
        Public Sub New(action As Action)
            Caption = ""
            Me.action = action
        End Sub
    End Class

    Public Enum MyParentCommandType
        CommandCreation
        BarCreation
    End Enum

    Public Class ParentBarButtonInfo
        Inherits BarButtonInfo
        Public Sub New(viewModel As MVVMBarViewModel, type As MyParentCommandType)
            MyBase.New(Sub() Execute(type, viewModel))
        End Sub

        Private Shared Sub Execute(type As MyParentCommandType, viewModel As MVVMBarViewModel)
            Select Case type
                Case MyParentCommandType.CommandCreation
                    viewModel.Bars(0).Commands.Add(CreateNewBarButtonInfo(viewModel))
                Case MyParentCommandType.BarCreation
                    Dim model As BarViewModel = ViewModelSource.Create(Function() New BarViewModel() With {
                        .Name = "New Bar"
                    })
                    model.Commands.Add(CreateNewBarButtonInfo(viewModel))
                    viewModel.Bars.Add(model)
            End Select
        End Sub
        Private Shared Function CreateNewBarButtonInfo(viewModel As MVVMBarViewModel) As BarButtonInfo
            Dim caption = "New Command"
            Dim action As Action = Sub() viewModel.MessageBoxService.ShowMessage(String.Format("Command ""{0}"" executed", caption))
            Dim glyph = DXImageExtension.CreateImageSource("image")
            Return ViewModelSource.Create(Function() New BarButtonInfo(action) With {
                .Caption = caption,
                .SmallGlyph = glyph
            })
        End Function
    End Class
    Public Class GroupBarButtonInfo
        Inherits BarButtonInfo
        Public Sub New()
            MyBase.New(Nothing)
            Commands = New ObservableCollection(Of BarButtonInfo)()
        End Sub
        Public Overridable Property Commands As ObservableCollection(Of BarButtonInfo)
    End Class
End Namespace
