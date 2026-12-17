Imports System
Imports System.Windows.Controls

Namespace PropertyGridDemo
    Public Class VisualizerPanel
        Inherits StackPanel
        Public Event Changed As EventHandler
        Protected Overrides Sub OnVisualChildrenChanged(visualAdded As System.Windows.DependencyObject, visualRemoved As System.Windows.DependencyObject)
            MyBase.OnVisualChildrenChanged(visualAdded, visualRemoved)
            Dispatcher.BeginInvoke(New Action(AddressOf RaiseChanged))
        End Sub
        Private Sub RaiseChanged()
            RaiseEvent Changed(Me, EventArgs.Empty)
        End Sub
    End Class
End Namespace
