Imports System.Windows
Imports DevExpress.Xpf.Bars

Namespace RibbonDemo
    Public Partial Class PainterWindow
        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub OnEditValueChanged(sender As Object, e As RoutedEventArgs)
            NavigationTree.ExitMenuMode(True, False)
        End Sub
    End Class
End Namespace
