Imports System.Windows

Namespace GridDemo
    Public Partial Class GroupMerging
        Inherits GridDemoModule
        Public Sub New()
            InitializeComponent()
            MainWindow.CommonRibbon.ExportGrid = grid
            MainWindow.CommonRibbon.ReportService = rmsGroupMerging
        End Sub

        Private Sub OnGroupByOrderDateAndCountryThenCityMergedClick(sender As Object, e As RoutedEventArgs)
            grid.ClearGrouping()
            grid.GroupBy("OrderDate")
            GroupByCountryThenCity(True)
        End Sub
        Private Sub OnGroupByCountryThenCityMergedClick(sender As Object, e As RoutedEventArgs)
            grid.ClearGrouping()
            GroupByCountryThenCity(True)
        End Sub
        Private Sub OnGroupByCountryThenCityUnmergedClick(sender As Object, e As RoutedEventArgs)
            grid.ClearGrouping()
            GroupByCountryThenCity(False)
        End Sub
        Private Sub OnClearGroupingClick(sender As Object, e As RoutedEventArgs)
            grid.ClearGrouping()
        End Sub
        Private Sub GroupByCountryThenCity(groupMerge As Boolean)
            grid.GroupBy("Country")
            grid.GroupBy("City", groupMerge)
        End Sub
    End Class
End Namespace
