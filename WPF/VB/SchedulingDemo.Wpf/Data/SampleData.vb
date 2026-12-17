Imports System
Imports System.Collections.ObjectModel
Imports System.Linq
Imports DevExpress.Data.Utils
Imports DevExpress.Mvvm

Namespace SchedulingDemo
    Public Class SampleDataGenerator

        Private _Appointments As System.Collections.ObjectModel.ObservableCollection(Of SchedulingDemo.AppointmentData), _Resources As System.Collections.ObjectModel.ObservableCollection(Of SchedulingDemo.ResourceData), _DayCount As Integer, _ResourceCount As Integer, _AppointmentsPerDay As Integer
        Private Shared Statuses As Integer() = New Integer() {0, 1, 2, 2, 2, 2, 2, 2, 4}
        Private Shared Labels As Integer() = New Integer() {0, 2, 2, 2, 2, 2, 2, 2, 3, 4, 6, 6}
        Private Shared rnd As NonCryptographicRandom = NonCryptographicRandom.Default

        Private Shared Function CreateResource(i As Integer) As ResourceData
            Dim resource As ResourceData = New ResourceData()
            resource.Caption = "Resource " & (i + 1).ToString()
            resource.Id = i
            Return resource
        End Function

        Private Shared Function CreateAppointment(i As Integer, startDate As Date, duration As TimeSpan, resourceCount As Integer) As AppointmentData
            Dim start As Date = startDate.Add(New TimeSpan(rnd.Next(0, 23), rnd.Next(0, 60), 0))
            Dim res As AppointmentData = New AppointmentData()
            res.Id = i
            res.StartTime = start
            res.EndTime = start + duration
            res.Subject = "Apt #" & (i + 1).ToString()
            res.Location = "Location " & (i + 1).ToString()
            res.Description = "Appointment Description " & (i + 1).ToString()
            res.LabelKey = Labels(rnd.Next(0, Labels.Count()))
            res.ResourceId = rnd.Next(0, resourceCount)
            res.StatusKey = Statuses(rnd.Next(0, Statuses.Count()))
            Return res
        End Function

        Private appointmentsPerDayField As Integer
        Private useAllDayAppointments As Boolean

        Private startDate As Date
        Private endDate As Date
        Public Sub New()
            Me.New(Date.Today, False)
        End Sub
        Public Sub New(startDate As Date, useAllDayAppointments As Boolean)
            Appointments = New ObservableCollection(Of AppointmentData)()
            Resources = New ObservableCollection(Of ResourceData)()
            Me.startDate = startDate
            endDate = startDate
            appointmentsPerDayField = 0
            Me.useAllDayAppointments = useAllDayAppointments
        End Sub

        Public Property Appointments As ObservableCollection(Of AppointmentData)
            Get
                Return _Appointments
            End Get
            Private Set(value As ObservableCollection(Of AppointmentData))
                _Appointments = value
            End Set
        End Property

        Public Property Resources As ObservableCollection(Of ResourceData)
            Get
                Return _Resources
            End Get
            Private Set(value As ObservableCollection(Of ResourceData))
                _Resources = value
            End Set
        End Property

        Public Property DayCount As Integer
            Get
                Return _DayCount
            End Get
            Private Set(value As Integer)
                _DayCount = value
            End Set
        End Property

        Public Property ResourceCount As Integer
            Get
                Return _ResourceCount
            End Get
            Private Set(value As Integer)
                _ResourceCount = value
            End Set
        End Property

        Public Property AppointmentsPerDay As Integer
            Get
                Return _AppointmentsPerDay
            End Get
            Private Set(value As Integer)
                _AppointmentsPerDay = value
            End Set
        End Property

        Public Sub Clear()
            Appointments.Clear()
            Resources.Clear()
            endDate = startDate
            appointmentsPerDayField = 0
        End Sub

        Public Sub SetUp(dayCount As Integer, resourceCount As Integer, appointmentsPerDay As Integer)
            If dayCount <= 0 OrElse resourceCount <= 0 OrElse appointmentsPerDay <= 0 Then Return
            If Me.DayCount = dayCount AndAlso Me.ResourceCount = resourceCount AndAlso Me.AppointmentsPerDay = appointmentsPerDay Then Return
            Me.DayCount = dayCount
            Me.ResourceCount = resourceCount
            Me.AppointmentsPerDay = appointmentsPerDay
            Dim appointmentsPerDayChanged = appointmentsPerDayField <> appointmentsPerDay
            Dim resourcesUpdated = UpdateResources(resourceCount)
            If appointmentsPerDayChanged Then
                appointmentsPerDayField = appointmentsPerDay
                Appointments.Clear()
                endDate = startDate
                UpdateDayCount(dayCount)
                Return
            End If
            UpdateDayCount(dayCount)
            If resourcesUpdated Then UpdateAppointmentResources()
        End Sub

        Private Function UpdateResources(newResourceCount As Integer) As Boolean
            If newResourceCount = Resources.Count Then Return False
            Dim oldResourceCount As Integer = Resources.Count()
            For i = 0 To oldResourceCount - newResourceCount - 1
                Resources.RemoveAt(Resources.Count - 1)
            Next
            For i As Integer = 0 To newResourceCount - oldResourceCount - 1
                Resources.Add(CreateResource(Resources.Count))
            Next
            Return True
        End Function

        Private Function UpdateDayCount(newDayCount As Integer) As Boolean
            Dim newEndDate = startDate.AddDays(newDayCount)
            If newEndDate.Equals(endDate) Then Return False
            Dim [date] = endDate

            While [date] > newEndDate
                For i = 0 To appointmentsPerDayField - 1
                    Appointments.RemoveAt(Appointments.Count - 1)
                Next

                [date] -= TimeSpan.FromDays(1)
            End While
            Dim date1 = endDate

            While date1 < newEndDate
                For i = 0 To appointmentsPerDayField - 1
                    Appointments.Add(CreateAppointment(Appointments.Count - 1, date1, CalculateDuration(i), Resources.Count))
                Next

                date1 += TimeSpan.FromDays(1)
            End While
            endDate = newEndDate
            Return True
        End Function

        Private Function CalculateDuration(i As Integer) As TimeSpan
            If useAllDayAppointments Then Return If(i Mod 10 = 0, TimeSpan.FromDays(rnd.Next(1, 5)), TimeSpan.FromMinutes(rnd.Next(1, 20) * 10))
            Return TimeSpan.FromMinutes(rnd.Next(1, 8) * 10)
        End Function

        Private Sub UpdateAppointmentResources()
            For Each apt In Appointments
                apt.ResourceId = rnd.Next(0, Resources.Count)
            Next
        End Sub
    End Class

    Public Class AppointmentData
        Inherits BindableBase
        Private Shared ResourceIdName As String = GetPropertyName(Function() CType(Nothing, AppointmentData).ResourceId)

        Private resourceIdField As Integer
        Public Sub New()
        End Sub

        Public Property StartTime As Date
        Public Property EndTime As Date
        Public Property Subject As String
        Public Property Location As String
        Public Property Description As String
        Public Property TimeZoneId As String
        Public Property Id As Integer
        Public Property LabelKey As Object
        Public Property StatusKey As Object
        Public Property AllDay As Boolean
        Public Property ReminderInfo As String
        Public Property Type As Integer?
        Public Property RecurrenceInfo As String
        Public Property ResourceId As Integer
            Get
                Return resourceIdField
            End Get
            Set(value As Integer)
                SetProperty(resourceIdField, value, ResourceIdName)
            End Set
        End Property
    End Class
    Public Class ResourceData
        Public Sub New()
        End Sub

        Public Property Caption As String
        Public Property Id As Integer
    End Class
End Namespace
