Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Data
Imports System.Windows.Media
Imports DevExpress.Mvvm.Native
Imports DevExpress.Xpf.Grid
Imports DevExpress.Xpf.PropertyGrid

Namespace PropertyGridDemo
    Public Partial Class CollectionEditingModule
        Inherits PropertyGridDemoModule
        Public Sub New()
            InitializeComponent()
        End Sub
        Private Sub OnVisualizerPanelLoaded(sender As Object, e As RoutedEventArgs)
            grid.ItemsSource = New List(Of Object) From {
                root
            }
        End Sub

        Private Sub OnVisualizerPanelChanged(sender As Object, e As EventArgs)
            If grid IsNot Nothing Then grid.RefreshData()
        End Sub

        Private Sub pGrid_CustomExpand(sender As Object, args As CustomExpandEventArgs)
            If args.IsInitializing Then
                args.Row.Children.FirstOrDefault()
            End If
        End Sub

        Private Sub pGrid_CollectionButtonsVisibility(sender As Object, e As CollectionButtonsVisibilityEventArgs)
            If e.ButtonKind = CollectionButtonKind.Add Then
                Dim collection = CType(e.Value, UIElementCollection)
                e.IsVisible = collection.Count <= 5
            End If
            If e.ButtonKind = CollectionButtonKind.Remove Then
                Dim button = TryCast(e.Value, Button)
                If button IsNot Nothing AndAlso String.Equals(TryCast(button.Content, String), "Button", StringComparison.Ordinal) Then e.IsVisible = False
            End If
        End Sub
        Private Sub pGrid_CollectionButtonClick(sender As Object, e As CollectionButtonClickEventArgs)
            If e.ButtonKind = CollectionButtonKind.Add Then
                Dim collection = CType(e.Value, UIElementCollection)
                e.DefaultAction.Invoke(New Button With {
                    .Content = "Button " & collection.OfType(Of Button)().Count().ToString()
                })
                e.Handled = True
            End If
        End Sub

        Private Sub XamlInitializer_Initialize(sender As Object, e As InstanceInitializeEventArgs)
            e.Instance.HorizontalAlignment = HorizontalAlignment.Center
            e.Instance.Margin = New Thickness(5)
            If e.Type Is GetType(Button) OrElse e.Type Is GetType(CheckBox) Then e.Instance.Content = e.Name
            If e.Type Is GetType(TextBox) Then e.Instance.Text = e.Name
        End Sub
    End Class

    Public Class VisualItemsSelector
        Implements IChildNodesSelector
        Public Property Initializer As IInstanceInitializer
        Private Function SelectChildren(item As Object) As IEnumerable Implements IChildNodesSelector.SelectChildren
            Dim list As List(Of FrameworkElement) = New List(Of FrameworkElement)()
            Dim fe = CType(item, FrameworkElement)
            If Initializer.Types.Any(Function(typeInfo) item.GetType() Is typeInfo.Type) Then Return Nothing
            For i = 0 To VisualTreeHelper.GetChildrenCount(fe) - 1
                list.Add(CType(VisualTreeHelper.GetChild(fe, i), FrameworkElement))
            Next
            Return list
        End Function
    End Class
    Public Class ItemsSourceConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Return New List(Of Object) From {
                value
            }
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
    Public Class GetNameConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Return If(value IsNot Nothing, value.GetType().Name, String.Empty)
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
End Namespace
