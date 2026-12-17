Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Windows
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.Scheduling
Imports DevExpress.Xpf.Scheduling.iCalendar
Imports Microsoft.Win32

Namespace SchedulingDemo.ViewModels
    Public Class EmployeeWorkScheduleDemoViewModel
        Public Overridable Property Start As Date
        Public ReadOnly Property Calendars As IEnumerable(Of WorkCalendar)
            Get
                Return WorkData.Calendars
            End Get
        End Property
        Public ReadOnly Property Appointments As IEnumerable(Of WorkAppointment)
            Get
                Return WorkData.Appointments
            End Get
        End Property

        Public Sub New()
            Start = TodayStart
            Init()
        End Sub
        Private Sub Init()
            Enumerable.ToList(WorkData.Calendars).ForEach(Sub(x) x.IsVisible = False)
            Enumerable.ToList(CalendarsSupport).ForEach(Sub(x) x.IsVisible = True)
        End Sub

        Public Sub OutlookImport(scheduler As SchedulerControl)
            OutlookExchange(scheduler, OutlookExchangeType.Import)
        End Sub
        Public Sub OutlookExport(scheduler As SchedulerControl)
            OutlookExchange(scheduler, OutlookExchangeType.Export)
        End Sub
        Public Sub iCalendarImport(scheduler As SchedulerControl)
            Dim importer As ICalendarImporter = New ICalendarImporter(scheduler)
            Using stream = OpenRead("Calendar", "iCalendar files (*.ics)|*.ics")
                If stream IsNot Nothing Then importer.Import(stream)
            End Using
        End Sub
        Public Sub iCalendarExport(scheduler As SchedulerControl)
            Dim exporter As ICalendarExporter = New ICalendarExporter(scheduler)
            Using stream = OpenWrite("Calendar", "iCalendar files (*.ics)|*.ics")
                If stream IsNot Nothing Then
                    exporter.Export(stream)
                    stream.Flush()
                End If
            End Using
        End Sub
        Private Sub OutlookExchange(scheduler As SchedulerControl, exchangeType As OutlookExchangeType)
            Try
                Dim outlookCalendarPaths As String() = DevExpress.XtraScheduler.Outlook.OutlookExchangeHelper.GetOutlookCalendarPaths()
                If outlookCalendarPaths Is Nothing OrElse outlookCalendarPaths.Length = 0 Then Return

                Dim optionsWindow As OutlookExchangeOptionsWindow = New OutlookExchangeOptionsWindow()
                optionsWindow.DataContext = OutlookExchangeOptionsWindowViewModel.Create(scheduler, exchangeType, outlookCalendarPaths)
                optionsWindow.Owner = Window.GetWindow(scheduler)
                optionsWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner
                optionsWindow.ShowDialog()
            Catch
                ThemedMessageBox.Show("Import from MS Outlook", String.Format("Unable to {0}." & Microsoft.VisualBasic.vbLf & "Check whether MS Outlook is installed.", "get the list of available calendars from Microsoft Outlook"), MessageBoxButton.OK, MessageBoxImage.Warning)
            End Try
        End Sub
        Private Function OpenRead(fileName As String, filter As String) As Stream
            Dim dialog As OpenFileDialog = New OpenFileDialog() With {
                .FileName = fileName,
                .Filter = filter,
                .FilterIndex = 1
            }
            If dialog.ShowDialog() <> True Then Return Nothing
            Return dialog.OpenFile()
        End Function
        Private Function OpenWrite(fileName As String, filter As String) As Stream
            Dim dialog As SaveFileDialog = New SaveFileDialog() With {
                .FileName = fileName,
                .Filter = filter,
                .FilterIndex = 1
            }
            If dialog.ShowDialog() <> True Then Return Nothing
            Return dialog.OpenFile()
        End Function
    End Class
End Namespace
