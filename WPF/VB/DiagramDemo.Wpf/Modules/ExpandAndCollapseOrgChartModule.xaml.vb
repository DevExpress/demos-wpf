Imports DevExpress.Diagram.Demos
Imports DevExpress.Xpf.Diagram

Namespace DiagramDemo
    Public Partial Class ExpandAndCollapseOrgChartModule
        Inherits DiagramDemoModule
        Public Sub New()
            InitializeComponent()
            MainWindow.InitCommonRibbon(Nothing)
            orgChartBehavior.ItemsSource = GetOrgChartEmployees()
        End Sub
        Private Sub OnItemsGenerated(sender As Object, e As DiagramItemsGeneratedEventArgs)
            For Each item In e.GeneratedItems
                item.ThemeStyleId = GetStyleID(item)
            Next
        End Sub
    End Class
End Namespace
