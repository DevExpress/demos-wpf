Imports System.Windows

Namespace PivotGridDemo
    Public Partial Class Groups
        Inherits PivotGridDemoModule
        Public Sub New()
            InitializeComponent()
            MainWindow.CommonRibbon.ExportPivotGrid = pivotGrid
        End Sub
        Private Sub UpdateGroupsExpanded(expanded As Boolean)
            For Each group In pivotGrid.Groups
                For Each field In group
                    field.ExpandedInFieldsGroup = expanded
                Next
            Next
        End Sub
        Private Sub Collapse_Click(sender As Object, e As RoutedEventArgs)
            UpdateGroupsExpanded(False)
        End Sub
        Private Sub Expand_Click(sender As Object, e As RoutedEventArgs)
            UpdateGroupsExpanded(True)
        End Sub
    End Class
End Namespace
