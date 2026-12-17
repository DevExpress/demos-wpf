Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports DevExpress.DemoData
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.Scheduling

Namespace GridDemo
    <DevExpress.Xpf.DemoBase.CodeFile("ModuleResources/DragDropCustomDataViewModel.(cs)")>
    Public Partial Class DragDropCustomData
        Inherits GridDemoModule
        Public Sub New()
            InitializeComponent()
            MainWindow.CommonRibbon.ExportGrid = grid
            MainWindow.CommonRibbon.ReportService = rmsDragDropCustomData
            AddHandler ModuleUnloaded, AddressOf OnDragDropCustomDataUnloaded
        End Sub
        Private Sub OnDragDropCustomDataUnloaded(sender As Object, e As RoutedEventArgs)
            scheduler.DataSource = Nothing
        End Sub

        Private Sub OnStartRecordDrag(sender As Object, e As StartRecordDragEventArgs)
            e.Data.SetData(GetType(IEnumerable(Of SchedulerTask)), e.Records.Cast(Of SchedulerTask)())
            e.Handled = True
        End Sub
        Private Sub OnDragRecordOver(sender As Object, e As DragRecordOverEventArgs)
            If e.IsFromOutside AndAlso e.Data.GetDataPresent(GetType(IEnumerable(Of AppointmentItemData))) Then
                e.Effects = DragDropEffects.Move
                e.Handled = True
            End If
        End Sub
        Private Sub OnDropRecord(sender As Object, e As DropRecordEventArgs)
            If e.Data.GetDataPresent(GetType(IEnumerable(Of AppointmentItemData))) Then
                Dim appointments = CType(e.Data.GetData(GetType(IEnumerable(Of AppointmentItemData))), IEnumerable(Of AppointmentItemData))
                Dim dataObject = New DataObject()
                dataObject.SetData(New RecordDragDropData(appointments.[Select](Function(x) CreateTask(x)).ToArray()))
                e.Data = dataObject
                e.Effects = DragDropEffects.Move
            End If
        End Sub
        Private Sub OnStartAppointmentDragFromOutside(sender As Object, e As StartAppointmentDragFromOutsideEventArgs)
            If e.Data.GetDataPresent(GetType(IEnumerable(Of SchedulerTask))) Then Enumerable.ToList(CType(e.Data.GetData(GetType(IEnumerable(Of SchedulerTask))), IEnumerable(Of SchedulerTask))).ForEach(Sub(x) e.DragAppointments.Add(CreateAppointment(x)))
        End Sub
        Private Sub OnResizeAppointmentOver(sender As Object, e As ResizeAppointmentOverEventArgs)
            If e.ResizeAppointment.Duration.TotalHours < 1 Then
                If e.ResizeHandle = ResizeHandle.End Then
                    e.ResizeAppointment.End += TimeSpan.FromHours(1) - e.ResizeAppointment.Duration
                Else
                    Dim [end] = e.ResizeAppointment.End
                    e.ResizeAppointment.Start -= TimeSpan.FromHours(1) - e.ResizeAppointment.Duration
                    e.ResizeAppointment.End = [end]
                End If
            End If
        End Sub
        Private Function CreateAppointment(task As SchedulerTask) As AppointmentItem
            Return New AppointmentItem With {
                .Subject = task.Subject,
                .LabelId = task.Priority,
                .Description = task.Description,
                .Start = New Date(),
                .[End] = New Date() + task.Duration,
                .AllDay = task.AllDay
            }
        End Function
        Private Function CreateTask(appointment As AppointmentItemData) As SchedulerTask
            Return New SchedulerTask With {
                .Subject = appointment.Subject,
                .Priority = If(TypeOf appointment.LabelId Is IssuePriority, CType(appointment.LabelId, IssuePriority), IssuePriority.Low),
                .Description = appointment.Description,
                .Duration = appointment.End - appointment.Start,
                .AllDay = appointment.AllDay
            }
        End Function
    End Class
End Namespace
