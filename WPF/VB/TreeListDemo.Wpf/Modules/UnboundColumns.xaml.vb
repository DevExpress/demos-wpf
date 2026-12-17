Imports System
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Data

Namespace TreeListDemo
    Public Partial Class UnboundColumns
        Inherits TreeListDemoModule
        Public Sub New()
            InitializeComponent()
            MainWindow.InitRibbon(treeList)
            treeList.View.ExpandAllNodes()
        End Sub

        Private Sub showExpressionEditorButton_Click(sender As Object, e As RoutedEventArgs)
            treeList.View.ShowUnboundExpressionEditor(treeList.Columns(CStr(CType(columnsList.SelectedItem, ListBoxItem).Tag)))
        End Sub

        Private Sub view_UnboundExpressionEditorCreated(sender As Object, e As DevExpress.Xpf.Grid.UnboundExpressionEditorEventArgs)
            e.AutoCompleteExpressionEditorControl.Context.Columns.Add(New DevExpress.Data.Controls.ExpressionEditor.ColumnInfo() With {
                .Name = "Title",
                .Category = "Columns",
                .Type = GetType(String),
                .Description = "string Title"
            })
            e.AutoCompleteExpressionEditorControl.Context.Columns.Add(New DevExpress.Data.Controls.ExpressionEditor.ColumnInfo() With {
                .Name = "FirstName",
                .Category = "Columns",
                .Type = GetType(String),
                .Description = "string FirstName"
            })
            e.AutoCompleteExpressionEditorControl.Context.Columns.Add(New DevExpress.Data.Controls.ExpressionEditor.ColumnInfo() With {
                .Name = "LastName",
                .Category = "Columns",
                .Type = GetType(String),
                .Description = "string LastName"
            })
            e.AutoCompleteExpressionEditorControl.Context.Columns.Add(New DevExpress.Data.Controls.ExpressionEditor.ColumnInfo() With {
                .Name = "BirthDate",
                .Category = "Columns",
                .Type = GetType(Date),
                .Description = "string BirthDate"
            })
        End Sub
    End Class
    Public Class BooleanToVisibilityConverter
        Implements IValueConverter
        Private Function Convert(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.Convert
            If TypeOf value Is Boolean AndAlso CBool(value) Then Return Visibility.Visible
            Return Visibility.Collapsed
        End Function

        Private Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
End Namespace
