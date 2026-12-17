Imports System
Imports System.Linq
Imports DevExpress.Data.Utils
Imports DevExpress.Mvvm
Imports DevExpress.Mvvm.POCO

Namespace MVVMDemo.Services
    Public Class OpenFolderDialogServiceViewModel
        Public Overridable Property OpenedFolders As String
        Public Sub ShowDialog()
            Dim service As IOpenFolderDialogService = GetService(Of IOpenFolderDialogService)()
            Dim directory = SafeEnvironment.GetUserFolderPath(Environment.SpecialFolder.MyDocuments)
            If service.ShowDialog(Nothing, directory) Then
                Dim folderNames = service.Folders.[Select](Function(folderInfo) folderInfo.Path)
                OpenedFolders = String.Join(Environment.NewLine, folderNames)
            End If
        End Sub
    End Class
End Namespace
