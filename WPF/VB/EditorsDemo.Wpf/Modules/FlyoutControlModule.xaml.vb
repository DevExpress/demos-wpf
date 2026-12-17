Imports System.Windows

Namespace EditorsDemo
    Public Partial Class FlyoutControlModule
        Inherits EditorsDemoModule
        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub OpenInnerFlyout(sender As Object, e As RoutedEventArgs)
            Dim element As FrameworkElement = TryCast(sender, FrameworkElement)
            If element Is Nothing Then Return
            flyoutControl.PlacementTarget = LayoutRoot
            flyoutControl.Style = GetFlyoutStyle(element.Name)
            flyoutControl.IsOpen = True
        End Sub
        Private Sub OpenFlyout(sender As Object, e As RoutedEventArgs)
            Dim element As FrameworkElement = TryCast(sender, FrameworkElement)
            If element Is Nothing Then Return
            flyoutControl.PlacementTarget = element
            flyoutControl.Style = GetFlyoutStyle(element.Name)
            flyoutControl.IsOpen = True
        End Sub
        Private Function GetFlyoutStyle(key As String) As Style
            Return TryCast(Resources(key), Style)
        End Function
    End Class
End Namespace
