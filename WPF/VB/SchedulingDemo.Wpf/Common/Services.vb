Imports System.Windows
Imports DevExpress.Mvvm.UI
Imports DevExpress.Xpf.Scheduling
Imports DevExpress.XtraScheduler.Reporting

Namespace SchedulingDemo
    Public Interface ISchedulerReportService
        Function CreateReport(template As ReportTemplate) As ISchedulerReport
        Sub ShowPrintPreview(template As ReportTemplate)
    End Interface
    Public Class SchedulerReportService
        Inherits ServiceBase
        Implements ISchedulerReportService
        Public Shared ReadOnly SchedulerProperty As DependencyProperty = DependencyProperty.Register("Scheduler", GetType(SchedulerControl), GetType(SchedulerReportService), New PropertyMetadata(Nothing))
        Public Property Scheduler As SchedulerControl
            Get
                Return CType(GetValue(SchedulerProperty), SchedulerControl)
            End Get
            Set(value As SchedulerControl)
                SetValue(SchedulerProperty, value)
            End Set
        End Property

        Private Function CreateReport(template As ReportTemplate) As ISchedulerReport Implements ISchedulerReportService.CreateReport
            Dim res = Scheduler.CreateReport(template)
            res.CreateDocument()
            Return res
        End Function
        Private Sub ShowPrintPreview(template As ReportTemplate) Implements ISchedulerReportService.ShowPrintPreview
            Scheduler.ShowPrintPreview(template)
        End Sub
    End Class
End Namespace
