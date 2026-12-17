Imports System
Imports System.Linq
Imports System.Windows
Imports System.Windows.Input
Imports DevExpress.Mvvm
Imports DevExpress.Mvvm.UI
Imports DevExpress.Utils
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.Core.Native
Imports DevExpress.Xpf.DemoBase
Imports DevExpress.Xpf.Grid
Imports DevExpress.Xpf.Printing

Namespace TreeListDemo
    Public Class TreeListDemoModule
        Inherits DemoModule
        Private Shared ReadOnly TreeListControlPropertyKey As DependencyPropertyKey
        Public Shared ReadOnly TreeListControlProperty As DependencyProperty
        Shared Sub New()
            TreeListControlPropertyKey = DependencyProperty.RegisterReadOnly("TreeListControl", GetType(TreeListControl), GetType(TreeListDemoModule), New PropertyMetadata(Nothing))
            TreeListControlProperty = TreeListControlPropertyKey.DependencyProperty
        End Sub

        Public Property TreeListControl As TreeListControl
            Get
                Return CType(GetValue(TreeListControlProperty), TreeListControl)
            End Get
            Protected Set(value As TreeListControl)
                SetValue(TreeListControlPropertyKey, value)
            End Set
        End Property
        Protected Overrides Sub HidePopupContent()
            If TreeListControl IsNot Nothing Then TreeListControl.View.HideColumnChooser()
            MyBase.HidePopupContent()
        End Sub
        Protected Overridable ReadOnly Property ShowBorder As Boolean
            Get
                Return False
            End Get
        End Property
        Public Overrides Sub OnApplyTemplate()
            MyBase.OnApplyTemplate()
            If TreeListControl Is Nothing Then
                TreeListControl = If(TryCast(Content, TreeListControl), LayoutTreeHelper.GetVisualChildren(CType(Content, DependencyObject)).OfType(Of TreeListControl)().FirstOrDefault())
            End If
            If OptionsDataContext Is Nothing Then OptionsDataContext = TreeListControl
            If TreeListControl IsNot Nothing Then TreeListControl.ShowBorder = ShowBorder
        End Sub
    End Class

    Public Class PrintTreeListDemoModule
        Inherits TreeListDemoModule
        Private _ShowPrintPreview As System.Windows.Input.ICommand, _ShowPrintPreviewInNewTab As System.Windows.Input.ICommand
        Private dxTabControlCore As DXTabControl
        Public Sub New()
            ShowPrintPreview = New DelegateCommand(Of Object)(Sub(p) OnShowPrintPreview(CStr(p)))
            ShowPrintPreviewInNewTab = New DelegateCommand(Of Object)(Sub(p) OnShowPrintPreviewInNewTab(CStr(p)))
        End Sub

        Public Property ShowPrintPreview As ICommand
            Get
                Return _ShowPrintPreview
            End Get
            Private Set(value As ICommand)
                _ShowPrintPreview = value
            End Set
        End Property

        Public Property ShowPrintPreviewInNewTab As ICommand
            Get
                Return _ShowPrintPreviewInNewTab
            End Get
            Private Set(value As ICommand)
                _ShowPrintPreviewInNewTab = value
            End Set
        End Property
        Public Property DXTabControl As DXTabControl
            Get
                Return dxTabControlCore
            End Get
            Set(value As DXTabControl)
                If DXTabControl Is value Then Return
                If DXTabControl IsNot Nothing Then RemoveHandler DXTabControl.TabHidden, New TabControlTabHiddenEventHandler(AddressOf OnTabHidden)
                dxTabControlCore = value
                OptionsDataContext = CSharpImpl.__Assign(TreeListControl, If(dxTabControlCore Is Nothing, Nothing, CType(CType(dxTabControlCore.Items(0), DXTabItem).Content, TreeListControl)))
                If DXTabControl IsNot Nothing Then AddHandler DXTabControl.TabHidden, New TabControlTabHiddenEventHandler(AddressOf OnTabHidden)
                If TreeListControl IsNot Nothing Then TreeListControl.ShowBorder = MyBase.ShowBorder
            End Set
        End Property
        Protected ReadOnly Property View As TreeListView
            Get
                Return TreeListControl.View
            End Get
        End Property
        Protected Overridable Sub OnShowPrintPreview(documentName As String)
            PrintHelper.ShowRibbonPrintPreviewDialog(LayoutHelper.FindParentObject(Of Window)(Me), TreeListControl.View, documentName)
        End Sub
        Protected Overridable Sub OnShowPrintPreviewInNewTab(documentName As String)
            Dim link As PrintableControlLink = New PrintableControlLink(TreeListControl.View)
            Dim preview As DocumentPreviewControl = New DocumentPreviewControl() With {
                .DocumentSource = link
            }
            Dim tabItem = CreateTabItem(preview, documentName)
            tabItem.Tag = link
            DXTabControl.Items.Add(tabItem)
            DXTabControl.SelectedItem = tabItem
            link.CreateDocument(True)
        End Sub
        Protected Overridable Function CreateTabItem(preview As DocumentPreviewControl, documentName As String) As DXTabItem
            Return New DXTabItem() With {
                .AllowHide = DefaultBoolean.True,
                .Content = preview,
                .Header = documentName
            }
        End Function
        Protected Sub RemoveTab(tabItem As DXTabItem)
            If tabItem.Tag IsNot Nothing Then CType(tabItem.Tag, PrintableControlLink).Dispose()
            tabItem.Content = Nothing
            DXTabControl.Items.Remove(tabItem)
        End Sub
        Protected Overrides Sub Clear()
            MyBase.Clear()
            For i = DXTabControl.Items.Count - 1 To 0 Step -1
                RemoveTab(CType(DXTabControl.Items(i), DXTabItem))
            Next
            DXTabControl = Nothing
        End Sub
        Private Sub OnTabHidden(sender As Object, e As TabControlTabHiddenEventArgs)
            RemoveTab(CType(DXTabControl.Items(e.TabIndex), DXTabItem))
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
