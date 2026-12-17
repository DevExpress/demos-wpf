Imports System.Windows
Imports System.Windows.Controls
Imports DevExpress.Xpf.Gantt

Namespace GanttDemo
    Public Partial Class GanttDemoRibbon
        Inherits UserControl
        Public Shared ReadOnly ExportGanttProperty As DependencyProperty = DependencyProperty.Register("ExportGantt", GetType(GanttControl), GetType(GanttDemoRibbon), New PropertyMetadata(Nothing))
        Public Property ExportGantt As GanttControl
            Get
                Return CType(GetValue(ExportGanttProperty), GanttControl)
            End Get
            Set(value As GanttControl)
                SetValue(ExportGanttProperty, value)
            End Set
        End Property
        Public Sub New()
            InitializeComponent()
        End Sub
    End Class
End Namespace
