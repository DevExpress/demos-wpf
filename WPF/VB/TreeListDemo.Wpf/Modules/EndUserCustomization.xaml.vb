Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports System.Windows.Data
Imports System.Windows.Media
Imports DevExpress.Xpf.DemoBase.DataClasses
Imports DevExpress.Xpf.Grid

Namespace TreeListDemo
    Public Partial Class EndUserCustomization
        Inherits TreeListDemoModule
        Private maxId As Integer
        Public Sub New()
            InitializeComponent()
            MainWindow.InitRibbon(treeList)
            maxId = EmployeesWithPhotoData.DataSource.Max(Function(x) x.Id)
        End Sub

        Private Sub lbSummary_SelectedIndexChanged(sender As Object, e As RoutedEventArgs)
            If lbSummary.SelectedIndex = 0 Then
                TreeListControl.View.TotalSummaryPosition = TotalSummaryPosition.Bottom
                TreeListControl.View.ShowFixedTotalSummary = False
            Else
                TreeListControl.View.TotalSummaryPosition = TotalSummaryPosition.None
                TreeListControl.View.ShowFixedTotalSummary = True
            End If
        End Sub
        Private Sub OnInitNewNode(sender As Object, e As TreeList.TreeListNodeEventArgs)
            maxId += 1
            view.SetNodeValue(e.Node, "Id", maxId)
        End Sub
    End Class
    Public Class EmployeeCategoryImageSelector
        Inherits TreeListNodeImageSelector
        Implements IValueConverter
        Shared Sub New()
            ImageCache = New Dictionary(Of String, ImageSource)()
        End Sub
        Private Shared ImageCache As Dictionary(Of String, ImageSource)
        Public Overrides Function [Select](rowData As TreeList.TreeListRowData) As ImageSource
            Dim empl As Employee = TryCast(rowData.Row, Employee)
            If empl Is Nothing Then Return Nothing
            Return GetImageByGroupName(empl.GroupName)
        End Function

        Public Shared Function GetImageByGroupName(groupName As String) As ImageSource
            If Equals(groupName, Nothing) Then Return Nothing
            Dim value As ImageSource
            If ImageCache.TryGetValue(groupName, value) Then Return value
            Dim image = GetGroupImage(groupName)
            ImageCache.Add(groupName, image)
            Return image
        End Function

        Private Function Convert(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.Convert
            Return GetImageByGroupName(CStr(value))
        End Function

        Private Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
#Region "Converters"
    Public Class NavigationStyleToIsEnabledConverter
        Implements IValueConverter
        Private Function Convert(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.Convert
            If value Is Nothing Then Return True
            Return CType(value, GridViewNavigationStyle) <> GridViewNavigationStyle.Row
        End Function
        Private Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
    Public Class HeaderToImageConverter
        Implements IValueConverter
        Private Function Convert(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.Convert
            If value Is Nothing Then Return Nothing
            Return GetHeaderImage(CStr(value).Replace(" ", String.Empty))
        End Function
        Private Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class

#End Region
End Namespace
