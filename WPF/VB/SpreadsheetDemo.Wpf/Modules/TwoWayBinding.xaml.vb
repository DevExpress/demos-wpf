Imports DevExpress.Spreadsheet
Imports System

Namespace SpreadsheetDemo
    Public Partial Class TwoWayBinding
        Inherits SpreadsheetDemoModule
        Public Sub New()
            InitializeComponent()
            MainWindow.CommonRibbon.Init(Nothing)
        End Sub

        Private Sub spreadsheet_DocumentLoaded(sender As Object, e As EventArgs)
            Dim workbook = spreadsheet.Document
            Dim sheet = workbook.Worksheets(0)

            ' bind grid to worksheet range
            Dim expenses = sheet.Tables(0)
            Dim options As RangeDataSourceOptions = New RangeDataSourceOptions()
            options.PreserveFormulas = True
            options.SkipHiddenRows = True
            grid.ItemsSource = expenses.DataRange.GetDataSource(options)
        End Sub
    End Class
End Namespace
