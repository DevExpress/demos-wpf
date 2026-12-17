Imports System.Windows
Imports DevExpress.Spreadsheet
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.Spreadsheet

Namespace SpreadsheetDemo
    Public Partial Class FirstLook
        Inherits SpreadsheetDemoModule
        Public Sub New()
            InitializeComponent()
            MainWindow.CommonRibbon.Init(spreadsheetControl1)
            MainWindow.CommonRibbon.SelectedPage = DefaultBarItemNames.RibbonPage_Home
        End Sub

        Private Sub spreadsheetControl1_InvalidFormatException(sender As Object, e As SpreadsheetInvalidFormatExceptionEventArgs)
            ThemedMessageBox.Show("Error", String.Format("Cannot open the file '{0}' because the file format or file extension is not valid." & Microsoft.VisualBasic.vbLf & "Verify that file has not been corrupted and that the file extension matches the format of the file.", e.SourceUri), MessageBoxButton.OK, MessageBoxImage.Error)
        End Sub

        Private Sub spreadsheetControl1_DocumentClosing(sender As Object, e As System.ComponentModel.CancelEventArgs)
            If spreadsheetControl1.Modified Then
                Dim currentFileName = spreadsheetControl1.Options.Save.CurrentFileName
                Dim message = If(Not String.IsNullOrEmpty(currentFileName), String.Format("Do you want to save the changes you made for '{0}'?", currentFileName), "Do you want to save the changes?")
                Dim result = ThemedMessageBox.Show("Warning", message, MessageBoxButton.YesNoCancel, MessageBoxImage.Warning)
                If result = MessageBoxResult.Yes Then spreadsheetControl1.SaveDocument()
                e.Cancel = result = MessageBoxResult.Cancel
            End If
        End Sub
    End Class
End Namespace
