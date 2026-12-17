Imports DevExpress.Xpf.Grid
Imports System.ComponentModel
Imports System.Windows

Namespace GridDemo
    <DevExpress.Xpf.DemoBase.CodeFile("ModuleResources/GroupIntervalData.(cs)")>
    Public Partial Class SortBySummary
        Inherits GridDemoModule
#Region "static"
        Public Shared ReadOnly IsSelectedProperty As DependencyProperty
        Shared Sub New()
            IsSelectedProperty = DependencyProperty.RegisterAttached("IsSelected", GetType(Boolean), GetType(SortBySummary), New PropertyMetadata(False))
        End Sub
        Public Shared Sub SetIsSelected(element As DependencyObject, value As Boolean)
            element.SetValue(IsSelectedProperty, value)
        End Sub
        Public Shared Function GetIsSelected(element As DependencyObject) As Integer
            Return element.GetValue(IsSelectedProperty)
        End Function
#End Region
        Public Sub New()
            InitializeComponent()
            MainWindow.CommonRibbon.ExportGrid = grid
            MainWindow.CommonRibbon.ReportService = rmsSortBySummary
            grid.GroupBy("OrderDate")
            sortModeList.SelectedIndex = 0
        End Sub
        Private ReadOnly Property CurrentSortOrder As ListSortDirection
            Get
                Return If(sortModeList.SelectedIndex Mod 2 = 0, ListSortDirection.Ascending, ListSortDirection.Descending)
            End Get
        End Property
        Private ReadOnly Property CurrentSummaryItemIndex As Integer
            Get
                Return sortModeList.SelectedIndex \ 2
            End Get
        End Property
        Private Sub sortModeList_SelectionChanged(sender As Object, e As DevExpress.Xpf.Editors.EditValueChangedEventArgs)
            grid.GroupSummarySortInfo.Clear()
            For i = 0 To grid.GroupSummary.Count - 1
                Dim item = grid.GroupSummary(i)
                If i = CurrentSummaryItemIndex Then
                    SetIsSelected(item, True)
                    grid.GroupSummarySortInfo.Add(New GridGroupSummarySortInfo(item, "OrderDate", CurrentSortOrder))
                Else
                    SetIsSelected(item, False)
                End If
            Next
        End Sub
    End Class
End Namespace
