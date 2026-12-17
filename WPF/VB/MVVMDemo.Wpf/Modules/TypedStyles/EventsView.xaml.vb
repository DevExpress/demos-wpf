Imports System.Windows
Imports System.Windows.Controls

Namespace MVVMDemo.TypedStylesDemo
    Public Partial Class EventsView
        Inherits UserControl
        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub OnButtonLocalClick(sender As Object, e As RoutedEventArgs)
            MessageBox.Show("Local click")
        End Sub

        Private Sub OnContainerAttachedClick(sender As Object, e As RoutedEventArgs)
            MessageBox.Show("Container attached click")
        End Sub
    End Class
End Namespace
