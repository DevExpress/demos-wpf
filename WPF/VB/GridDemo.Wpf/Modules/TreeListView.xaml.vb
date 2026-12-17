Imports DevExpress.IconLibrary
Imports DevExpress.Xpf.DemoBase.DataClasses
Imports DevExpress.Xpf.Grid
Imports System
Imports System.Linq
Imports System.Windows.Media

Namespace GridDemo
    Public Partial Class TreeListView
        Inherits GridDemoModule
        Private maxId As Integer
        Public Sub New()
            InitializeComponent()
            MainWindow.CommonRibbon.ExportGrid = treeList
            maxId = EmployeesWithPhotoData.DataSource.Max(Function(x) x.Id)
        End Sub
        Private Sub OnInitNewNode(sender As Object, e As TreeList.TreeListNodeEventArgs)
            view.SetNodeValue(e.Node, "Id", Threading.Interlocked.Increment(maxId))
        End Sub
    End Class
    Public Class EmployeeCategoryImageSelector
        Inherits TreeListNodeImageSelector
        Public Overrides Function [Select](rowData As TreeList.TreeListRowData) As ImageSource
            Dim empl As Employee = TryCast(rowData.Row, Employee)
            If empl Is Nothing OrElse String.IsNullOrEmpty(empl.GroupName) Then Return Nothing
            Return GetGroupImage(empl.GroupName, IconSize.Size16)
        End Function
    End Class
End Namespace
