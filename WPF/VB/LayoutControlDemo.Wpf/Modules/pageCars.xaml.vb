Imports System.Windows
Imports System.Windows.Controls
Imports DevExpress.Xpf.DemoBase
Imports DevExpress.Xpf.LayoutControl

Namespace LayoutControlDemo
    <CodeFile("ViewModels/VehiclesViewModel.(cs)")>
    Public Partial Class pageCars
        Inherits LayoutControlDemoModule
        Public Sub New()
            InitializeComponent()
        End Sub
    End Class

    Public Class CarDataTemplateSelector
        Inherits DataTemplateSelector
        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim control = CType(container, FlowLayoutControl)
            Return CType(control.Resources(item.GetType().Name & "DataTemplate"), DataTemplate)
        End Function
    End Class
End Namespace
