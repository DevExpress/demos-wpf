Imports System.Linq
Imports System.Windows
Imports DevExpress.Mvvm
Imports DevExpress.Mvvm.Native
Imports DevExpress.Utils
Imports DevExpress.Xpf.Bars
Imports DevExpress.Xpf.PivotGrid

Namespace PivotGridDemo
    Public Partial Class ContextMenu
        Inherits PivotGridDemoModule
        Public Sub New()
            InitializeComponent()
            MainWindow.CommonRibbon.ExportPivotGrid = pivotGrid
        End Sub

        Private Sub PivotGridDemoModule_Loaded(sender As Object, e As RoutedEventArgs)
            pivotGrid.BestFit(FieldArea.ColumnArea, True, False)
        End Sub

        Private Sub OnPivotGridShowMenu(sender As Object, e As PopupMenuShowingEventArgs)
            If e.MenuType.Equals(PivotGridMenuType.Header) AndAlso e.GetFieldInfo().Field.Area = FieldArea.DataArea Then
                e.Customizations.Add(New BarItemLinkSeparator())
                Dim item As BarSubItem = New BarSubItem() With {
                    .Content = "Summary Type"
                }
                e.Customizations.Add(item)
                For Each type As FieldSummaryType In GetType(FieldSummaryType).GetValues().Cast(Of FieldSummaryType)().Except(FieldSummaryType.Custom.Yield())
                    item.ItemLinks.Add(New BarButtonItem() With {
                        .Name = "item" & type.ToString(),
                        .Content = type.ToString(),
                        .CommandParameter = New FieldSummaryItem() With {
                            .Type = type,
                            .Field = e.GetFieldInfo().Field
                        },
                        .Command = New DelegateCommand(Of FieldSummaryItem)(AddressOf SetFieldSummaryType, AddressOf CanSetFieldSummaryType)
                    })
                Next
            End If
        End Sub

        Private Sub SetFieldSummaryType(item As FieldSummaryItem)
            item.Field.SummaryType = item.Type
            item.Field.CellFormat = GetFormat(item.Type, item.Field)
            pivotGrid.BestFit(FieldArea.ColumnArea, True, False)
        End Sub

        Private Function GetFormat(fieldSummaryType As FieldSummaryType, field As PivotGridField) As String
            If field Is fieldQuantity Then Return ""
            Select Case fieldSummaryType
                Case FieldSummaryType.Sum, FieldSummaryType.Median, FieldSummaryType.Mode
                    Return "N"
                Case FieldSummaryType.Custom, FieldSummaryType.Max, FieldSummaryType.Min
                    Return "c"
                Case FieldSummaryType.Count
                    Return ""
                Case FieldSummaryType.Average
                    Return If(field Is fieldDiscount, "p", "c")
                Case FieldSummaryType.StdDev, FieldSummaryType.StdDevp, FieldSummaryType.Var, FieldSummaryType.Varp
                    Return "p"
            End Select
            Return String.Empty
        End Function

        Private Function CanSetFieldSummaryType(item As FieldSummaryItem) As Boolean
            Return Not Equals(item.Field.SummaryType, item.Type)
        End Function
    End Class

    Public Class FieldSummaryItem
        Public Property Field As PivotGridField
        Public Property Type As FieldSummaryType
    End Class
End Namespace
