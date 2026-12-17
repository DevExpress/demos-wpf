Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Drawing
Imports System.Globalization
Imports System.Linq
Imports DevExpress.Data
Imports DevExpress.Xpf.Editors
Imports DevExpress.Xpf.Editors.Settings
Imports DevExpress.Xpf.Grid

Namespace GridDemo
    Public Partial Class MultiCellSelection
        Inherits GridDemoModule
        Public Sub New()
            InitializeComponent()
            MainWindow.CommonRibbon.ExportGrid = grid
            AssignDataSource()
            SelectCells()
        End Sub
        Private Shared ReadOnly dxLogo As String() = {" dd ", " dd ", " ddd", " d d", " d d", " d d", " d d", " d d", " ddd", " dd ", " dd ", "    ", " x x", " x x", " xxx", " xxx", "  x ", "  x ", "  x ", " xxx", " xxx", " x x", " x x"}



        Private Sub SelectCells()
            grid.BeginSelection()
            Dim points = dxLogo.SelectMany(Function(s, y) s.[Select](Function(c, x) If(c <> " "c, New Point(x, y), CType(Nothing, Point?))))
            For Each point In points.Where(Function(x) x IsNot Nothing)
                view.SelectCell(point.Value.Y, view.VisibleColumns(point.Value.X + 1))
            Next
            grid.EndSelection()
        End Sub

        Private Sub AssignDataSource()
            grid.ItemsSource = Data
            grid.Columns("Date").Fixed = FixedStyle.Left
            grid.Columns("Date").SortOrder = ColumnSortOrder.Descending
            grid.Columns("Date").ShowInColumnChooser = False
            Dim actualVisibleColumns As List(Of GridColumn) = New List(Of GridColumn)()
            For Each col In view.VisibleColumns
                If Not Equals(col.FieldName, "Date") Then actualVisibleColumns.Add(col)
            Next
            For i = 0 To actualVisibleColumns.Count - 1
                Dim column = actualVisibleColumns(i)
                grid.TotalSummary.Add(New GridSummaryItem() With {
                    .FieldName = column.FieldName,
                    .SummaryType = SummaryItemType.Sum,
                    .DisplayFormat = "${0:N}"
                })
                column.EditSettings = New SpinEditSettings() With {
                    .MaskType = MaskType.Numeric,
                    .MaskUseAsDisplayFormat = True,
                    .Mask = "c",
                    .MaskCulture = New CultureInfo("en-US")
                }
            Next
            view.FocusedRowHandle = 0
            Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Loaded, New Action(AddressOf BestFitCore))
        End Sub

        Private Sub BestFitCore()
            view.BestFitColumn(grid.Columns("Date"))
        End Sub


        Private Sub Button_Click(sender As Object, e As System.Windows.RoutedEventArgs)
            SelectCells(True)
        End Sub
        Private Sub Button_Click_1(sender As Object, e As System.Windows.RoutedEventArgs)
            SelectCells(False)
        End Sub

        Private Sub SelectCells(shouldSelectTopValues As Boolean)
            Dim list As List(Of KeyValuePair(Of GridCell, Integer)) = New List(Of KeyValuePair(Of GridCell, Integer))()
            Dim actualVisibleColumns As List(Of GridColumn) = New List(Of GridColumn)()
            For Each col In view.VisibleColumns
                If Not Equals(col.FieldName, "Date") Then actualVisibleColumns.Add(col)
            Next
            For i = 0 To grid.VisibleRowCount - 1
                For j = 0 To actualVisibleColumns.Count - 1
                    list.Add(New KeyValuePair(Of GridCell, Integer)(New GridCell(i, actualVisibleColumns(j)), CInt(grid.GetCellValue(i, actualVisibleColumns(j)))))
                Next
            Next
            list.Sort(Function(x, y) Compare(x, y, shouldSelectTopValues))

            grid.BeginSelection()
            view.DataControl.UnselectAll()
            For i = 0 To Math.Min(20, list.Count) - 1
                view.SelectCell(list(list.Count - i - 1).Key.RowHandle, list(list.Count - i - 1).Key.Column)
            Next
            grid.EndSelection()
        End Sub

        Private Shared Function Compare(x As KeyValuePair(Of GridCell, Integer), y As KeyValuePair(Of GridCell, Integer), shouldSelectTopValues As Boolean) As Integer
            If shouldSelectTopValues Then
                Return Comparer(Of Integer).Default.Compare(x.Value, y.Value)
            Else
                Return Comparer(Of Integer).Default.Compare(y.Value, x.Value)
            End If
        End Function
    End Class
End Namespace
