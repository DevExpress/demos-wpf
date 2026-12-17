using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using DevExpress.Mvvm.UI.Interactivity;
using DevExpress.Xpf.Accordion;

namespace DevExpress.DevAV.Behaviors {
    
    public class ModuleFilterPaneBehavior : Behavior<AccordionControl> {
        public static readonly DependencyProperty ModuleProperty =
            DependencyProperty.Register(nameof(Module), typeof(object), typeof(ModuleFilterPaneBehavior),
                new PropertyMetadata(null, (d, e) => ((ModuleFilterPaneBehavior)d).UpdateVisibility()));
        public static readonly DependencyProperty SelectedModuleProperty =
            DependencyProperty.Register(nameof(SelectedModule), typeof(object), typeof(ModuleFilterPaneBehavior),
                new PropertyMetadata(null, (d, e) => ((ModuleFilterPaneBehavior)d).UpdateVisibility()));
        public static readonly DependencyProperty PaneStateProperty =
            DependencyProperty.Register(nameof(PaneState), typeof(AccordionPaneState), typeof(ModuleFilterPaneBehavior),
                new FrameworkPropertyMetadata(AccordionPaneState.None, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
        
        
        public static readonly DependencyProperty IsPaneOpenProperty =
            DependencyProperty.Register(nameof(IsPaneOpen), typeof(bool), typeof(ModuleFilterPaneBehavior),
                new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, (d, e) => ((ModuleFilterPaneBehavior)d).SyncToPane()));

        static readonly DependencyPropertyDescriptor PaneStateDescriptor =
            DependencyPropertyDescriptor.FromProperty(AccordionControl.PaneStateProperty, typeof(AccordionControl));
        static readonly DependencyPropertyDescriptor IsExpandedDescriptor =
            DependencyPropertyDescriptor.FromProperty(AccordionControl.IsExpandedProperty, typeof(AccordionControl));

        public object Module {
            get { return GetValue(ModuleProperty); }
            set { SetValue(ModuleProperty, value); }
        }
        public object SelectedModule {
            get { return GetValue(SelectedModuleProperty); }
            set { SetValue(SelectedModuleProperty, value); }
        }
        public AccordionPaneState PaneState {
            get { return (AccordionPaneState)GetValue(PaneStateProperty); }
            set { SetValue(PaneStateProperty, value); }
        }
        public bool IsPaneOpen {
            get { return (bool)GetValue(IsPaneOpenProperty); }
            set { SetValue(IsPaneOpenProperty, value); }
        }

        protected override void OnAttached() {
            base.OnAttached();
            PaneStateDescriptor.AddValueChanged(AssociatedObject, OnPaneStateChanged);
            IsExpandedDescriptor.AddValueChanged(AssociatedObject, OnIsExpandedChanged);
            AssociatedObject.IsVisibleChanged += OnIsVisibleChanged;
            UpdateVisibility();
            SyncToPane();
        }
        protected override void OnDetaching() {
            PaneStateDescriptor.RemoveValueChanged(AssociatedObject, OnPaneStateChanged);
            IsExpandedDescriptor.RemoveValueChanged(AssociatedObject, OnIsExpandedChanged);
            AssociatedObject.IsVisibleChanged -= OnIsVisibleChanged;
            StopDeferringPaneState();
            base.OnDetaching();
        }
        void SyncToPane() {
            if(AssociatedObject == null || !AssociatedObject.IsVisible)
                return;
            AssociatedObject.SetCurrentValue(AccordionControl.IsExpandedProperty, IsPaneOpen);
            
            SyncFromPane();
        }
        void OnIsExpandedChanged(object sender, EventArgs e) {
            SyncFromPane();
        }
        void SyncFromPane() {
            if(AssociatedObject.IsVisible)
                IsPaneOpen = AssociatedObject.IsExpanded;
        }
        void UpdateVisibility() {
            if(AssociatedObject == null)
                return;
            bool isSelected = Module != null && ReferenceEquals(Module, SelectedModule);
            AssociatedObject.Visibility = isSelected ? Visibility.Visible : Visibility.Collapsed;
        }
        void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e) {
            SyncToPane();
            UpdatePaneState();
        }
        void OnPaneStateChanged(object sender, EventArgs e) {
            UpdatePaneState();
        }
        void UpdatePaneState() {
            if(!AssociatedObject.IsVisible || isPaneStateDeferred)
                return;
            var paneState = AssociatedObject.PaneState;
            
            
            if(PaneState == AccordionPaneState.Overlay && paneState != AccordionPaneState.Overlay && Mouse.Captured is System.Windows.Controls.Primitives.ButtonBase)
                DeferPaneStateUntilRelease();
            else
                PaneState = paneState;
        }
        bool isPaneStateDeferred;
        Window deferringWindow;
        void DeferPaneStateUntilRelease() {
            var window = Window.GetWindow(AssociatedObject);
            if(window == null) {
                PaneState = AssociatedObject.PaneState;
                return;
            }
            isPaneStateDeferred = true;
            deferringWindow = window;
            window.PreviewMouseLeftButtonUp += OnDeferringWindowRelease;
            window.Deactivated += OnDeferringWindowDeactivated;
        }
        void OnDeferringWindowRelease(object sender, MouseButtonEventArgs e) {
            FinishDeferringPaneState();
        }
        void OnDeferringWindowDeactivated(object sender, EventArgs e) {
            FinishDeferringPaneState();
        }
        void FinishDeferringPaneState() {
            UnsubscribeDeferringWindow();
            Dispatcher.BeginInvoke(new Action(() => {
                isPaneStateDeferred = false;
                if(AssociatedObject != null)
                    UpdatePaneState();
            }), DispatcherPriority.Input);
        }
        void StopDeferringPaneState() {
            UnsubscribeDeferringWindow();
            isPaneStateDeferred = false;
        }
        void UnsubscribeDeferringWindow() {
            if(deferringWindow == null)
                return;
            deferringWindow.PreviewMouseLeftButtonUp -= OnDeferringWindowRelease;
            deferringWindow.Deactivated -= OnDeferringWindowDeactivated;
            deferringWindow = null;
        }
    }
}
