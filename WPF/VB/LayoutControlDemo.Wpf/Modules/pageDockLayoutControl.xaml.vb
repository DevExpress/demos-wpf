Imports System.Windows
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.LayoutControl

Namespace LayoutControlDemo
    Public Partial Class pageDockLayoutControl
        Inherits LayoutControlDemoModule
        Private _LastClientItemZIndex As Integer

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub DockRadioButton_Click(sender As Object, e As RoutedEventArgs)
            Dim item = CType(PropertiesControl.SelectedItem, FrameworkElement)
            If DockLayoutControl.GetDock(item) = Dock.None OrElse DockLayoutControl.GetDock(item) = Dock.Client Then
                item.SetZIndex(System.Threading.Interlocked.Increment(_LastClientItemZIndex))
            Else
                item.SetZIndex(0)
            End If
            If DockLayoutControl.GetDock(item) = Dock.Client Then
                item.ClearValue(WidthProperty)
                item.ClearValue(HeightProperty)
            End If
        End Sub
    End Class
End Namespace
