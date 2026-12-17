Imports System
Imports System.Windows
Imports DevExpress.Xpf.Docking

Namespace DockingDemo
    Public Partial Class DocumentGroups
        Inherits DockingDemoModule
        Public Sub New()
            InitializeComponent()
        End Sub
        Private i As Integer
        Private Sub addEmptyButton_Click(sender As Object, e As RoutedEventArgs)
            Dim panel = dockManager.DockController.AddDocumentPanel(documentContainer)
            panel.Caption = "Empty Panel " & i.ToString()
            i += 1
            dockManager.Activate(panel)
        End Sub
        Private Sub addUserControlUriButton_Click(sender As Object, e As RoutedEventArgs)
            Dim panel As DocumentPanel = dockManager.DockController.AddDocumentPanel(documentContainer, New Uri("/DockingDemo;component/Layouts/ChildUserControl.xaml", UriKind.Relative))
            panel.Caption = "UserControl " & i.ToString()
            i += 1
            dockManager.Activate(panel)
        End Sub
        Private Sub addWindowUriButton_Click(sender As Object, e As RoutedEventArgs)
            Dim panel As DocumentPanel = dockManager.DockController.AddDocumentPanel(documentContainer, New Uri("/DockingDemo;component/Layouts/ChildWindow.xaml", UriKind.Relative))
            panel.Caption = "Window " & i.ToString()
            i += 1
            dockManager.Activate(panel)
        End Sub
        Private Sub addPageUriButton_Click(sender As Object, e As RoutedEventArgs)
            Dim panel As DocumentPanel = dockManager.DockController.AddDocumentPanel(documentContainer, New Uri("/DockingDemo;component/Layouts/ChildPage.xaml", UriKind.Relative))
            panel.Caption = "Page " & i.ToString()
            i += 1
            dockManager.Activate(panel)
        End Sub
    End Class
End Namespace
