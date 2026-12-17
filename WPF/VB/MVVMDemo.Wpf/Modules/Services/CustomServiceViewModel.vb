Imports DevExpress.Mvvm
Imports DevExpress.Mvvm.POCO
Imports System.IO
Imports System.Windows
Imports DevExpress.Data.Utils
Imports DevExpress.Security

Namespace MVVMDemo.Services
    Public Class CustomServiceViewModel
        Public Sub Export(format As ExportFormat)
            Dim path = SafePath.GetTempFileName(format.ToString().ToLower())

            Dim service As IExportService = GetRequiredService(Of IExportService)()
            Using file = System.IO.File.Create(path)
                service.Export(file, format)
            End Using

            If MessageBox.Show("Do you want to open the following file?" & Microsoft.VisualBasic.vbCrLf & path, "Open File", MessageBoxButton.YesNo) = MessageBoxResult.Yes Then
                SafeProcess.Start(path, Nothing, Sub(startInfo) startInfo.UseShellExecute = True)
            Else
                File.Delete(path)
            End If
        End Sub
    End Class
    Public Interface IExportService
        Sub Export(stream As Stream, format As ExportFormat)
    End Interface
    Public Enum ExportFormat
        Xlsx
        Pdf
    End Enum
End Namespace
