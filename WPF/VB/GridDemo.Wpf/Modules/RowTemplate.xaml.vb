Imports System.Reflection
Imports DevExpress.Xpf.Grid.Automation

Namespace GridDemo
    Public Partial Class RowTemplate
        Inherits GridDemoModule
        Public Sub New()
            InitializeComponent()
            MainWindow.CommonRibbon.ExportGrid = grid
            MainWindow.CommonRibbon.ReportService = rmsRowTemplate
        End Sub

        Private Sub TableView_AutomationRequested(sender As Object, e As System.Windows.RoutedEventArgs)
            Dim rowArgs As RowAutomationEventArgs = TryCast(e, RowAutomationEventArgs)
            If rowArgs IsNot Nothing Then
                Dim dataItem = rowArgs.Row
                If dataItem IsNot Nothing Then
                    Dim fullName = GetPropertyValue(dataItem, "FullName")
                    Dim title = GetPropertyValue(dataItem, "Title")
                    Dim hireDate = GetPropertyValue(dataItem, "HireDate")
                    Dim notes = GetPropertyValue(dataItem, "Notes")
                    Dim address = GetPropertyValue(dataItem, "Address")

                    rowArgs.AutomationValue = $"Name: {fullName}; " & $"Position: {title}; " & $"Hire Date: {CType(hireDate, Date?)?.ToLongDateString()}; " & $"About: {notes}; " & $"Address: {address}."
                End If
            End If
        End Sub

        Private Function GetPropertyValue(obj As Object, propertyName As String) As Object
            Dim [property] = obj.GetType().GetProperty(propertyName, BindingFlags.Public Or BindingFlags.Instance)
            Return [property]?.GetValue(obj)
        End Function
    End Class
End Namespace
