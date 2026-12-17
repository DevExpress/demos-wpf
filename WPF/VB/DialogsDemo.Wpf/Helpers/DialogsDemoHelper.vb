Imports System.Collections.Generic
Imports System.IO
Imports System.Windows
Imports DevExpress.Internal

Namespace DialogsDemo.Helpers
    Public Module DialogsDemoHelper
        Public Function GetDialogsDataPath(relativePath As String) As String
            Return Path.GetFullPath(DataDirectoryHelper.GetFile("Dialogs\" & relativePath, DataDirectoryHelper.DataFolderName))
        End Function
        Public Function GetPhotosPath(relativePath As String) As String
            Return Path.GetFullPath(DataDirectoryHelper.GetFile("Photos\" & relativePath, DataDirectoryHelper.DataFolderName))
        End Function
        Public Function GetDataStream(dataFileName As String) As Stream
            Dim path = GetDialogsDataPath(dataFileName)
            Return File.OpenRead(path)
        End Function
        Public Function GetMessageBoxResults(buttons As MessageBoxButton) As IList(Of MessageBoxResult)
            Dim resultButtons = New List(Of MessageBoxResult)()
            Select Case buttons
                Case MessageBoxButton.OK
                    resultButtons.Add(MessageBoxResult.OK)
                Case MessageBoxButton.OKCancel
                    resultButtons.Add(MessageBoxResult.OK)
                    resultButtons.Add(MessageBoxResult.Cancel)
                Case MessageBoxButton.YesNoCancel
                    resultButtons.Add(MessageBoxResult.Yes)
                    resultButtons.Add(MessageBoxResult.No)
                    resultButtons.Add(MessageBoxResult.Cancel)
                Case MessageBoxButton.YesNo
                    resultButtons.Add(MessageBoxResult.Yes)
                    resultButtons.Add(MessageBoxResult.No)
            End Select
            Return resultButtons
        End Function
    End Module
End Namespace
