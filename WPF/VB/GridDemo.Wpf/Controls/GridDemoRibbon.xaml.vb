Imports System.Windows
Imports System.Windows.Controls
Imports DevExpress.Xpf.Grid
Imports DevExpress.Xpf.Reports.UserDesigner.Extensions

Namespace GridDemo
    Public Partial Class GridDemoRibbon
        Inherits UserControl
        Public Shared ReadOnly ExportGridProperty As DependencyProperty = DependencyProperty.Register(NameOf(GridDemoRibbon.ExportGrid), GetType(GridControl), GetType(GridDemoRibbon), New PropertyMetadata(Nothing))
        Public Shared ReadOnly ReportServiceProperty As DependencyProperty = DependencyProperty.Register(NameOf(GridDemoRibbon.ReportService), GetType(GridReportManagerService), GetType(GridDemoRibbon), New PropertyMetadata(Nothing))

        Public Property ExportGrid As GridControl
            Get
                Return CType(GetValue(ExportGridProperty), GridControl)
            End Get
            Set(value As GridControl)
                SetValue(ExportGridProperty, value)
            End Set
        End Property
        Public Property ReportService As GridReportManagerService
            Get
                Return CType(GetValue(ReportServiceProperty), GridReportManagerService)
            End Get
            Set(value As GridReportManagerService)
                SetValue(ReportServiceProperty, value)
            End Set
        End Property

        Public Sub New()
            DataContext = Me
            InitializeComponent()
        End Sub
    End Class
End Namespace
