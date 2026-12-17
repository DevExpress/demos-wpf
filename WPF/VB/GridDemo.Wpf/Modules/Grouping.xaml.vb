Imports System.Windows

Namespace GridDemo
    Public Partial Class Grouping
        Inherits GridDemoModule
        Public Sub New()
            InitializeComponent()
            MainWindow.CommonRibbon.ExportGrid = grid
            MainWindow.CommonRibbon.ReportService = rmsGrouping
            GroupByCountryThenCity()
        End Sub
        Private Sub OnGroupByCountryThenCityClick(sender As Object, e As RoutedEventArgs)
            GroupByCountryThenCity()
        End Sub
        Private Sub OnGroupByCountryCityOrderDateClick(sender As Object, e As RoutedEventArgs)
            GroupByCountryThenCity()
            grid.GroupBy("OrderDate")
        End Sub
        Private Sub OnGroupByCityThenOrderDateClick(sender As Object, e As RoutedEventArgs)
            grid.ClearGrouping()
            grid.GroupBy("City")
            grid.GroupBy("OrderDate")
        End Sub
        Private Sub OnClearGroupingClick(sender As Object, e As RoutedEventArgs)
            grid.ClearGrouping()
        End Sub
        Private Sub GroupByCountryThenCity()
            grid.ClearGrouping()
            grid.GroupBy("Country")
            grid.GroupBy("City")
        End Sub
    End Class
End Namespace
