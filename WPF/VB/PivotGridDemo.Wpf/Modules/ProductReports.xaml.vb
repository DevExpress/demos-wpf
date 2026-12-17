Imports System
Imports System.Windows
Imports DevExpress.Xpf.Editors
Imports DevExpress.Xpf.PivotGrid


Namespace PivotGridDemo
    'TODO too much code to switch layout
    Public Partial Class ProductReports
        Inherits PivotGridDemoModule
        Public Sub New()
            InitializeComponent()
            MainWindow.CommonRibbon.ExportPivotGrid = pivotGrid
        End Sub
        Private Sub ReportsList_SelectionChanged(sender As Object, e As RoutedEventArgs)
            If fieldCategory Is Nothing Then Return

            fieldCategory.Area = FieldArea.RowArea
            fieldProduct.Area = FieldArea.FilterArea
            fieldQuarter.Area = FieldArea.FilterArea
            fieldYear.Area = FieldArea.FilterArea
            fieldAverageSale.Visible = False
            fieldMinimumSale.Visible = False
            fieldProduct.SortByField = Nothing
            fieldProduct.SortOrder = FieldSortOrder.Ascending
            fieldProduct.TopValueCount = 0
            fieldMonth.Area = FieldArea.FilterArea
            fieldMonth.Visible = False
            fieldQuarter.Area = FieldArea.FilterArea
            fieldCategory.TotalsVisibility = FieldTotalsVisibility.AutomaticTotals
            fieldCategory.CustomTotals.Clear()
            cbxShowCategories.Visibility = Visibility.Collapsed
            spGroupingLayout.Visibility = Visibility.Collapsed

            Select Case reportsList.SelectedIndex
                Case 0
                    fieldCategory.Area = FieldArea.RowArea
                    fieldProduct.Area = FieldArea.FilterArea
                Case 1
                    fieldCategory.Area = FieldArea.FilterArea
                    fieldProduct.Area = FieldArea.RowArea
                    cbxShowCategories.Visibility = Visibility.Visible
                Case 2
                    fieldMonth.Visible = True
                    fieldCategory.Area = FieldArea.RowArea
                    fieldProduct.Area = FieldArea.RowArea
                    fieldQuarter.Area = FieldArea.ColumnArea
                    fieldProduct.AreaIndex = 1
                    spGroupingLayout.Visibility = Visibility.Visible
                    ComboBoxEdit_SelectedIndexChanged(cbeGroupingLayout, e)
                Case 3
                    fieldCategory.TotalsVisibility = FieldTotalsVisibility.CustomTotals
                    fieldCategory.Area = FieldArea.RowArea
                    fieldProduct.Area = FieldArea.RowArea
                    fieldCategory.CustomTotals.Add(FieldSummaryType.Average)
                    fieldCategory.CustomTotals.Add(FieldSummaryType.Sum)
                    fieldCategory.CustomTotals.Add(FieldSummaryType.Max)
                    fieldCategory.CustomTotals.Add(FieldSummaryType.Min)
                    fieldMonth.Visible = True
                    fieldQuarter.Area = FieldArea.ColumnArea
                    fieldYear.Area = FieldArea.ColumnArea
                    fieldProduct.AreaIndex = 1
                Case 4
                    fieldQuarter.SetAreaPosition(FieldArea.RowArea, 0)
                    fieldCategory.Area = FieldArea.RowArea
                    fieldAverageSale.SetAreaPosition(FieldArea.DataArea, 1)
                    fieldMinimumSale.SetAreaPosition(FieldArea.DataArea, 2)
                    fieldAverageSale.Visible = CSharpImpl.__Assign(fieldMinimumSale.Visible, True)
                    fieldCategory.AreaIndex = 1
                Case 5
                    fieldProduct.Area = FieldArea.RowArea
                    fieldCategory.Area = FieldArea.RowArea
                    fieldProduct.SortByField = fieldSales
                    fieldProduct.SortOrder = FieldSortOrder.Descending
                    fieldProduct.TopValueCount = 3
                    fieldProduct.AreaIndex = 1
            End Select
        End Sub
        Private Sub cbxShowCategories_Checked(sender As Object, e As RoutedEventArgs)
            fieldCategory.Area = If(cbxShowCategories.IsChecked.Value, FieldArea.RowArea, FieldArea.FilterArea)
            fieldCategory.AreaIndex = 0
        End Sub
        Private Sub ComboBoxEdit_SelectedIndexChanged(sender As Object, e As RoutedEventArgs)
            If fieldMonth Is Nothing Then Return
            Select Case CType(sender, ComboBoxEdit).SelectedIndex
                Case 0
                    fieldQuarter.Area = FieldArea.FilterArea
                    fieldMonth.Area = FieldArea.FilterArea
                    fieldYear.Area = FieldArea.ColumnArea
                Case 1
                    fieldYear.Area = FieldArea.FilterArea
                    fieldMonth.Area = FieldArea.FilterArea
                    fieldQuarter.Area = FieldArea.ColumnArea
                Case 2
                    fieldYear.Area = FieldArea.FilterArea
                    fieldQuarter.Area = FieldArea.FilterArea
                    fieldMonth.Area = FieldArea.ColumnArea
                Case 3
                    fieldYear.Area = FieldArea.ColumnArea
                    fieldQuarter.Area = FieldArea.ColumnArea
                    fieldMonth.Area = FieldArea.ColumnArea
                    fieldYear.AreaIndex = 0
                    fieldQuarter.AreaIndex = 1
                    fieldMonth.AreaIndex = 2
            End Select
        End Sub

        Private Class CSharpImpl
            <Obsolete("Please refactor calling code to use normal Visual Basic assignment")>
            Shared Function __Assign(Of T)(ByRef target As T, value As T) As T
                target = value
                Return value
            End Function
        End Class
    End Class
End Namespace
