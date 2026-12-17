Imports DevExpress.Data
Imports DevExpress.Mvvm
Imports DevExpress.Xpf.Bars
Imports DevExpress.Xpf.Grid
Imports DevExpress.Xpf.Utils
Imports System
Imports System.Windows
Imports System.Windows.Input
Imports DevExpress.Data.Utils

Namespace GridDemo
    ''' <summary>
    ''' Interaction logic for BuiltInContextMenus.xaml
    ''' </summary>
    Public Partial Class BuiltInContextMenus
        Inherits GridDemoModule

        Private _DeleteRow As System.Windows.Input.ICommand, _CopyCellInfo As System.Windows.Input.ICommand, _CopyRowInfo As System.Windows.Input.ICommand
        Public Shared ReadOnly CellMenuInfoProperty As DependencyProperty = DependencyPropertyManager.Register("CellMenuInfo", GetType(GridCellMenuInfo), GetType(BuiltInContextMenus), New FrameworkPropertyMetadata(Nothing))

        Public Property DeleteRow As ICommand
            Get
                Return _DeleteRow
            End Get
            Private Set(value As ICommand)
                _DeleteRow = value
            End Set
        End Property

        Public Property CopyCellInfo As ICommand
            Get
                Return _CopyCellInfo
            End Get
            Private Set(value As ICommand)
                _CopyCellInfo = value
            End Set
        End Property

        Public Property CopyRowInfo As ICommand
            Get
                Return _CopyRowInfo
            End Get
            Private Set(value As ICommand)
                _CopyRowInfo = value
            End Set
        End Property

        Public Property CellMenuInfo As GridCellMenuInfo
            Get
                Return CType(GetValue(CellMenuInfoProperty), GridCellMenuInfo)
            End Get
            Set(value As GridCellMenuInfo)
                SetValue(CellMenuInfoProperty, value)
            End Set
        End Property

        Public Sub New()
            DeleteRow = New DelegateCommand(Of Object)(AddressOf OnDeleteRow)
            CopyCellInfo = New DelegateCommand(Of Object)(AddressOf OnCopyCellInfo)
            CopyRowInfo = New DelegateCommand(Of Object)(AddressOf OnCopyRowInfo)
            InitializeComponent()
            grid.GroupBy(colCountry)
        End Sub
        Private Sub TableView_ShowGridMenu(sender As Object, e As GridMenuEventArgs)
            Select Case e.MenuType
                Case GridMenuType.Column
                    If columnMenuRemoveItemCheck.IsChecked.Value Then e.Customizations.Add(New RemoveBarItemAndLinkAction() With {
.ItemName = DefaultColumnMenuItemNames.GroupBox
})
                    If Not columnMenuAddItemCheck.IsChecked.Value Then
                        e.Customizations.Add(New RemoveBarItemAndLinkAction() With {
                            .ItemName = "allowSortingItem"
                        })
                        e.Customizations.Add(New RemoveBarItemAndLinkAction() With {
                            .ItemName = "allowGroupingItem"
                        })
                    End If
                Case GridMenuType.GroupPanel
                    If groupPanelMenuRemoveItemCheck.IsChecked.Value Then e.Customizations.Add(New RemoveBarItemAndLinkAction() With {
.ItemName = DefaultColumnMenuItemNames.ClearGrouping
})
                    If Not groupPanelMenuAddItemCheck.IsChecked.Value Then
                        e.Customizations.Add(New RemoveBarItemAndLinkAction() With {
                            .ItemName = "allowAllSortingItem"
                        })
                        e.Customizations.Add(New RemoveBarItemAndLinkAction() With {
                            .ItemName = "allowAllGroupingItem"
                        })
                    End If
                Case GridMenuType.TotalSummary
                    If totalMenuRemoveItemCheck.IsChecked.Value Then e.Customizations.Add(New RemoveBarItemAndLinkAction() With {
.ItemName = DefaultSummaryMenuItemNames.Customize
})
                    If Not ReferenceEquals(e.MenuInfo.Column, colUnitPrice) Then e.Customizations.Add(New RemoveBarItemAndLinkAction() With {
.ItemName = "customSummaryMenuItem"
})
            End Select
            CellMenuInfo = If(e.MenuType = GridMenuType.RowCell, CType(e.MenuInfo, GridCellMenuInfo), Nothing)
        End Sub
        Private Sub OnDeleteRow(parameter As Object)
            If TypeOf parameter Is Integer Then view.DeleteRow(Convert.ToInt32(parameter))
        End Sub
        Private Sub OnCopyCellInfo(parameter As Object)
            Dim menuInfo As GridCellMenuInfo = TryCast(parameter, GridCellMenuInfo)
            If menuInfo IsNot Nothing AndAlso menuInfo.Row IsNot Nothing Then
                Dim text = GetCellText(menuInfo.Row.RowHandle.Value, menuInfo.Column)
                SetClibboardText(text)
            End If
        End Sub
        Private Sub OnCopyRowInfo(parameter As Object)
            If TypeOf parameter Is Integer Then
                grid.ClipboardCopyMode = ClipboardCopyMode.ExcludeHeader
                grid.CopyRowsToClipboard(New Integer() {Convert.ToInt32(parameter)})
                grid.ClipboardCopyMode = ClipboardCopyMode.IncludeHeader
            End If
        End Sub
        Private max, min As Decimal
        Private Sub grid_CustomSummary(sender As Object, e As CustomSummaryEventArgs)
            If Equals(e.SummaryProcess, CustomSummaryProcess.Start) Then
                min = Decimal.MinValue
            End If
            If e.SummaryProcess = CustomSummaryProcess.Calculate Then
                Dim value As Decimal = e.FieldValue
                If min = Decimal.MinValue Then
                    min = CSharpImpl.__Assign(max, value)
                Else
                    max = Math.Max(max, value)
                    min = Math.Min(min, value)
                End If
            End If
            If e.SummaryProcess = CustomSummaryProcess.Finalize Then e.TotalValue = (min + max) / 2
        End Sub

        Private customItemCore As GridSummaryItem
        Private ReadOnly Property CustomItem As GridSummaryItem
            Get
                If customItemCore Is Nothing Then customItemCore = GetCustomItem()
                Return customItemCore
            End Get
        End Property
        Private Function GetCustomItem() As GridSummaryItem
            For Each item In grid.TotalSummary
                If item.Tag IsNot Nothing AndAlso Equals(item.Tag.ToString(), "customItem") Then Return item
            Next
            Return Nothing
        End Function

        Private Sub grid_CustomSummaryExists(sender As Object, e As CustomSummaryExistEventArgs)
            If grid IsNot Nothing AndAlso Equals(e.Item, CustomItem) Then e.Exists = TryCast(view.TotalSummaryMenuCustomizations(0), BarCheckItem).IsChecked.Value
        End Sub
        Private Sub customSummaryMenuItem_CheckedChanged(sender As Object, e As ItemClickEventArgs)
            If grid IsNot Nothing Then CustomItem.SummaryType = If(TryCast(sender, BarCheckItem).IsChecked.Value, SummaryItemType.Custom, SummaryItemType.None)
        End Sub
        Private Sub SetClibboardText(text As String)
            SafeClipboardWin.Instance.SetText(text)
        End Sub

        Private Function GetCellText(rowHandle As Integer, column As ColumnBase) As String
            Return Convert.ToString(grid.GetCellValue(rowHandle, CType(column, GridColumn)))
        End Function

        Private Class CSharpImpl
            <Obsolete("Please refactor calling code to use normal Visual Basic assignment")>
            Shared Function __Assign(Of T)(ByRef target As T, value As T) As T
                target = value
                Return value
            End Function
        End Class
    End Class
End Namespace
