Imports DevExpress.Xpf.Reports.UserDesigner.Extensions
Imports System.Windows
Imports System.Windows.Controls

Namespace GridDemo
    Public Partial Class RecentReports
        Inherits UserControl
        Public Shared ReadOnly ReportServiceProperty As DependencyProperty = DependencyProperty.Register("ReportService", GetType(GridReportManagerService), GetType(RecentReports), New PropertyMetadata(Nothing))
        Public Property ReportService As GridReportManagerService
            Get
                Return CType(GetValue(ReportServiceProperty), GridReportManagerService)
            End Get
            Set(value As GridReportManagerService)
                SetValue(ReportServiceProperty, value)
            End Set
        End Property
        Public Sub New()
            InitializeComponent()
        End Sub
    End Class
End Namespace
