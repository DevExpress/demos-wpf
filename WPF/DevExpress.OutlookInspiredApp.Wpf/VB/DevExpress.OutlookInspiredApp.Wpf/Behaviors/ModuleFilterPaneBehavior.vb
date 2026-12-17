Imports System
Imports System.ComponentModel
Imports System.Windows
Imports System.Windows.Input
Imports System.Windows.Threading
Imports DevExpress.Mvvm.UI.Interactivity
Imports DevExpress.Xpf.Accordion

Namespace DevExpress.DevAV.Behaviors

    Public Class ModuleFilterPaneBehavior
        Inherits Behavior(Of AccordionControl)

        Public Shared ReadOnly ModuleProperty As DependencyProperty = DependencyProperty.Register(NameOf(ModuleFilterPaneBehavior.Module), GetType(Object), GetType(ModuleFilterPaneBehavior), New PropertyMetadata(Nothing, Sub(d, e) CType(d, ModuleFilterPaneBehavior).UpdateVisibility()))

        Public Shared ReadOnly SelectedModuleProperty As DependencyProperty = DependencyProperty.Register(NameOf(ModuleFilterPaneBehavior.SelectedModule), GetType(Object), GetType(ModuleFilterPaneBehavior), New PropertyMetadata(Nothing, Sub(d, e) CType(d, ModuleFilterPaneBehavior).UpdateVisibility()))

        Public Shared ReadOnly PaneStateProperty As DependencyProperty = DependencyProperty.Register(NameOf(ModuleFilterPaneBehavior.PaneState), GetType(AccordionPaneState), GetType(ModuleFilterPaneBehavior), New FrameworkPropertyMetadata(AccordionPaneState.None, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault))

        Public Shared ReadOnly IsPaneOpenProperty As DependencyProperty = DependencyProperty.Register(NameOf(ModuleFilterPaneBehavior.IsPaneOpen), GetType(Boolean), GetType(ModuleFilterPaneBehavior), New FrameworkPropertyMetadata(True, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, Sub(d, e) CType(d, ModuleFilterPaneBehavior).SyncToPane()))

        Private Shared ReadOnly PaneStateDescriptor As DependencyPropertyDescriptor = DependencyPropertyDescriptor.FromProperty(AccordionControl.PaneStateProperty, GetType(AccordionControl))

        Private Shared ReadOnly IsExpandedDescriptor As DependencyPropertyDescriptor = DependencyPropertyDescriptor.FromProperty(AccordionControl.IsExpandedProperty, GetType(AccordionControl))

        Public Property [Module] As Object
            Get
                Return GetValue(ModuleProperty)
            End Get

            Set(ByVal value As Object)
                SetValue(ModuleProperty, value)
            End Set
        End Property

        Public Property SelectedModule As Object
            Get
                Return GetValue(SelectedModuleProperty)
            End Get

            Set(ByVal value As Object)
                SetValue(SelectedModuleProperty, value)
            End Set
        End Property

        Public Property PaneState As AccordionPaneState
            Get
                Return CType(GetValue(PaneStateProperty), AccordionPaneState)
            End Get

            Set(ByVal value As AccordionPaneState)
                SetValue(PaneStateProperty, value)
            End Set
        End Property

        Public Property IsPaneOpen As Boolean
            Get
                Return CBool(GetValue(IsPaneOpenProperty))
            End Get

            Set(ByVal value As Boolean)
                SetValue(IsPaneOpenProperty, value)
            End Set
        End Property

        Protected Overrides Sub OnAttached()
            MyBase.OnAttached()
            Call PaneStateDescriptor.AddValueChanged(AssociatedObject, New EventHandler(AddressOf OnPaneStateChanged))
            Call IsExpandedDescriptor.AddValueChanged(AssociatedObject, New EventHandler(AddressOf OnIsExpandedChanged))
            AddHandler AssociatedObject.IsVisibleChanged, AddressOf OnIsVisibleChanged
            UpdateVisibility()
            SyncToPane()
        End Sub

        Protected Overrides Sub OnDetaching()
            Call PaneStateDescriptor.RemoveValueChanged(AssociatedObject, New EventHandler(AddressOf OnPaneStateChanged))
            Call IsExpandedDescriptor.RemoveValueChanged(AssociatedObject, New EventHandler(AddressOf OnIsExpandedChanged))
            RemoveHandler AssociatedObject.IsVisibleChanged, AddressOf OnIsVisibleChanged
            StopDeferringPaneState()
            MyBase.OnDetaching()
        End Sub

        Private Sub SyncToPane()
            If AssociatedObject Is Nothing OrElse Not AssociatedObject.IsVisible Then Return
            AssociatedObject.SetCurrentValue(AccordionControl.IsExpandedProperty, IsPaneOpen)
            SyncFromPane()
        End Sub

        Private Sub OnIsExpandedChanged(ByVal sender As Object, ByVal e As EventArgs)
            SyncFromPane()
        End Sub

        Private Sub SyncFromPane()
            If AssociatedObject.IsVisible Then IsPaneOpen = AssociatedObject.IsExpanded
        End Sub

        Private Sub UpdateVisibility()
            If AssociatedObject Is Nothing Then Return
            Dim isSelected As Boolean = [Module] IsNot Nothing AndAlso ReferenceEquals([Module], SelectedModule)
            AssociatedObject.Visibility = If(isSelected, Visibility.Visible, Visibility.Collapsed)
        End Sub

        Private Sub OnIsVisibleChanged(ByVal sender As Object, ByVal e As DependencyPropertyChangedEventArgs)
            SyncToPane()
            UpdatePaneState()
        End Sub

        Private Sub OnPaneStateChanged(ByVal sender As Object, ByVal e As EventArgs)
            UpdatePaneState()
        End Sub

        Private Sub UpdatePaneState()
            If Not AssociatedObject.IsVisible OrElse isPaneStateDeferred Then Return
            Dim paneState = AssociatedObject.PaneState
            If Me.PaneState = AccordionPaneState.Overlay AndAlso paneState <> AccordionPaneState.Overlay AndAlso TypeOf Mouse.Captured Is Windows.Controls.Primitives.ButtonBase Then
                DeferPaneStateUntilRelease()
            Else
                Me.PaneState = paneState
            End If
        End Sub

        Private isPaneStateDeferred As Boolean

        Private deferringWindow As Window

        Private Sub DeferPaneStateUntilRelease()
            Dim window = Windows.Window.GetWindow(AssociatedObject)
            If window Is Nothing Then
                PaneState = AssociatedObject.PaneState
                Return
            End If

            isPaneStateDeferred = True
            deferringWindow = window
            AddHandler window.PreviewMouseLeftButtonUp, AddressOf OnDeferringWindowRelease
            AddHandler window.Deactivated, AddressOf OnDeferringWindowDeactivated
        End Sub

        Private Sub OnDeferringWindowRelease(ByVal sender As Object, ByVal e As MouseButtonEventArgs)
            FinishDeferringPaneState()
        End Sub

        Private Sub OnDeferringWindowDeactivated(ByVal sender As Object, ByVal e As EventArgs)
            FinishDeferringPaneState()
        End Sub

        Private Sub FinishDeferringPaneState()
            UnsubscribeDeferringWindow()
            Dispatcher.BeginInvoke(New Action(Sub()
                isPaneStateDeferred = False
                If AssociatedObject IsNot Nothing Then UpdatePaneState()
            End Sub), DispatcherPriority.Input)
        End Sub

        Private Sub StopDeferringPaneState()
            UnsubscribeDeferringWindow()
            isPaneStateDeferred = False
        End Sub

        Private Sub UnsubscribeDeferringWindow()
            If deferringWindow Is Nothing Then Return
            RemoveHandler deferringWindow.PreviewMouseLeftButtonUp, AddressOf OnDeferringWindowRelease
            RemoveHandler deferringWindow.Deactivated, AddressOf OnDeferringWindowDeactivated
            deferringWindow = Nothing
        End Sub
    End Class
End Namespace
