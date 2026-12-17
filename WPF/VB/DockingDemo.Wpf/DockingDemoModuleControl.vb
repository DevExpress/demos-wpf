Imports System.Linq
Imports System.Windows
Imports DevExpress.Xpf.DemoBase
Imports DevExpress.Xpf.Docking

Namespace DockingDemo
    Public Class DockingDemoModule
        Inherits DemoModule

        Private _IsModuleLoaded As Boolean
        Public Shared ReadOnly ShouldRestoreOnActivateProperty As DependencyProperty = DependencyProperty.RegisterAttached("ShouldRestoreOnActivate", GetType(Boolean), GetType(DockingDemoModule))

        Public Sub New()
            AddHandler Loaded, AddressOf OnLoaded
            AddHandler ModuleLoaded, AddressOf OnModuleLoaded
        End Sub

        Protected Property IsModuleLoaded As Boolean
            Get
                Return _IsModuleLoaded
            End Get
            Private Set(value As Boolean)
                _IsModuleLoaded = value
            End Set
        End Property

        Public Shared Function GetShouldRestoreOnActivate(target As DependencyObject) As Boolean
            Return target.GetValue(ShouldRestoreOnActivateProperty)
        End Function
        Public Shared Sub SetShouldRestoreOnActivate(target As DependencyObject, value As Boolean)
            target.SetValue(ShouldRestoreOnActivateProperty, value)
        End Sub
        Protected Overrides Sub HidePopupContent()
            Dim containerList = DevExpress.Mvvm.UI.LayoutTreeHelper.GetVisualChildren(Me).OfType(Of DockLayoutManager)()
            For Each container In containerList
                HideFloatGroups(container)
            Next
            MyBase.HidePopupContent()
        End Sub
        Protected Overridable Sub OnLoaded(sender As Object, e As RoutedEventArgs)
            If IsModuleLoaded Then Return
            Dim containerList = DevExpress.Mvvm.UI.LayoutTreeHelper.GetVisualChildren(Me).OfType(Of DockLayoutManager)()
            For Each container In containerList
                HideFloatGroups(container)
            Next
        End Sub
        Protected Overrides Sub ShowPopupContent()
            MyBase.ShowPopupContent()
            Dim containerList = DevExpress.Mvvm.UI.LayoutTreeHelper.GetVisualChildren(Me).OfType(Of DockLayoutManager)()
            For Each container In containerList
                ShowFloatGroups(container)
            Next
        End Sub
        Private Sub HideFloatGroups(dockLayoutManager As DockLayoutManager)
            If dockLayoutManager.IsDisposing Then Return
            For Each floatGroup As FloatGroup In dockLayoutManager.FloatGroups
                If floatGroup.IsOpen Then
                    SetShouldRestoreOnActivate(floatGroup, True)
                    floatGroup.IsOpen = False
                End If
            Next
        End Sub
        Private Sub OnModuleLoaded(sender As Object, e As RoutedEventArgs)
            IsModuleLoaded = True
        End Sub
        Private Sub ShowFloatGroups(dockLayoutManager As DockLayoutManager)
            If dockLayoutManager.IsDisposing Then Return
            For Each floatGroup As FloatGroup In dockLayoutManager.FloatGroups
                If GetShouldRestoreOnActivate(floatGroup) Then
                    SetShouldRestoreOnActivate(floatGroup, False)
                    If Not dockLayoutManager.IsVisible Then
                        floatGroup.ShouldRestoreOnActivate = True
                    Else
                        floatGroup.IsOpen = True
                    End If
                End If
            Next
        End Sub
    End Class
End Namespace
