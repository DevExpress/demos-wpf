Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports DevExpress.Data.Utils
Imports DevExpress.DemoData
Imports DevExpress.DemoData.Models

Namespace GridDemo
    Public Class SchedulerTask
        Public Property Subject As String
        Public Property Priority As IssuePriority
        Public Property Duration As TimeSpan
        Public ReadOnly Property TotalHours As Integer
            Get
                Return Math.Ceiling(Duration.TotalHours)
            End Get
        End Property
        Public Property Description As String
        Public ReadOnly Property Name As String
            Get
                Return If(Not String.IsNullOrEmpty(Description), Description, Subject)
            End Get
        End Property
        Public Property AllDay As Boolean

        Public Overrides Function ToString() As String
            Return Subject
        End Function
    End Class

    Public Class Appointment
        Public Property Id As Integer
        Public Property LabelId As IssuePriority
        Public Property Start As Date
        Public Property [End] As Date
        Public Property OwnerId As Long
        Public Property Subject As String
        Public Property Description As String
        Public Property AllDay As Boolean
    End Class

    Public Class AppointmentType
        Public Property Priority As IssuePriority
        Public ReadOnly Property Caption As String
            Get
                Return Priority.ToString()
            End Get
        End Property
    End Class

    Public Class SchedulerTaskProvider
        Private _Inbox As System.Collections.Generic.IList(Of GridDemo.SchedulerTask), _Employees As System.Collections.Generic.IList(Of DevExpress.DemoData.Models.Employee), _AppointmentTypes As System.Collections.Generic.IList(Of GridDemo.AppointmentType), _Appointments As System.Collections.Generic.IList(Of GridDemo.Appointment)

        Public Property Inbox As IList(Of SchedulerTask)
            Get
                Return _Inbox
            End Get
            Protected Set(value As IList(Of SchedulerTask))
                _Inbox = value
            End Set
        End Property

        Public Property Employees As IList(Of Employee)
            Get
                Return _Employees
            End Get
            Protected Set(value As IList(Of Employee))
                _Employees = value
            End Set
        End Property

        Public Property AppointmentTypes As IList(Of AppointmentType)
            Get
                Return _AppointmentTypes
            End Get
            Protected Set(value As IList(Of AppointmentType))
                _AppointmentTypes = value
            End Set
        End Property

        Public Property Appointments As IList(Of Appointment)
            Get
                Return _Appointments
            End Get
            Protected Set(value As IList(Of Appointment))
                _Appointments = value
            End Set
        End Property

        Public Sub New()
            GenerateData()
        End Sub
        Private Sub GenerateData()
            Const appointmentsCount = 4
            Dim inboxTaskDescriptions As String() = GetAllSubjects().Skip(appointmentsCount).ToArray()
            Dim appointmentsDescriptions As String() = GetAllSubjects().Take(appointmentsCount).ToArray()
            Inbox = GenerateSchedulerTasks(inboxTaskDescriptions)
            Employees = GenerateEmployees()
            Appointments = GenerateAppointments(appointmentsDescriptions, GetOwnerIds(Employees))
            AppointmentTypes = GenerateAppointmentTypes()
        End Sub

        Private Shared Function GetAllSubjects() As IEnumerable(Of String)
            Return Subjects
        End Function
        Private Shared Function GenerateSchedulerTasks(descriptions As String()) As IList(Of SchedulerTask)
            Dim severityRandom = NonCryptographicRandom.Default
            Dim priorityRandom = NonCryptographicRandom.Default
            Dim durationRandom = NonCryptographicRandom.Default
            Return descriptions.[Select](Function(d) CreateSchedulerTask(d, severityRandom, priorityRandom, durationRandom)).ToList()
        End Function
        Private Shared Function CreateSchedulerTask(description As String, severityRandom As NonCryptographicRandom, priorityRandom As NonCryptographicRandom, durationRandom As NonCryptographicRandom) As SchedulerTask
            Return New SchedulerTask With {
                .Subject = GetSubject(description),
                .Priority = GetRandomEnumValue(Of IssuePriority)(priorityRandom),
                .Duration = TimeSpan.FromMinutes(durationRandom.Next(1, 5) * 60),
                .Description = description
            }
        End Function
        Private Shared Function GetSubject(description As String) As String
            If Not String.IsNullOrWhiteSpace(description) Then
                Dim charLocation = description.IndexOf("."c)
                If charLocation > 0 Then Return description.Substring(0, charLocation)
            End If
            Return String.Empty
        End Function
        Private Shared Function GetRandomEnumValue(Of T)(random As NonCryptographicRandom) As T
            Dim values = [Enum].GetValues(GetType(T))
            Return values.GetValue(random.Next(values.Length))
        End Function
        Private Shared Function GenerateEmployees() As IList(Of Employee)
            Const resourceCount = 3
            Return NWindDataProvider.Employees.Take(resourceCount).ToList()
        End Function
        Private Shared Function GetOwnerIds(employees As IEnumerable(Of Employee)) As Long()
            Return employees.[Select](Function(x) x.EmployeeID).ToArray()
        End Function
        Private Shared Function GenerateAppointmentTypes() As IList(Of AppointmentType)
            Dim appointmentType = New List(Of AppointmentType)()
            appointmentType.Add(New AppointmentType With {
                .Priority = IssuePriority.Low
            })
            appointmentType.Add(New AppointmentType With {
                .Priority = IssuePriority.High
            })
            appointmentType.Add(New AppointmentType With {
                .Priority = IssuePriority.Medium
            })
            Return appointmentType
        End Function
        Private Shared Function GenerateAppointments(descriptions As String(), ownerIds As Long()) As IList(Of Appointment)
            Dim appointments = New List(Of Appointment)()
            appointments.Add(New Appointment With {
                .Id = 0,
                .Subject = GetSubject(descriptions(0)),
                .Description = descriptions(0),
                .OwnerId = ownerIds(0),
                .LabelId = IssuePriority.Low,
                .Start = GetTime(9, 30),
                .[End] = GetTime(10, 30)
            })
            appointments.Add(New Appointment With {
                .Id = 1,
                .Subject = GetSubject(descriptions(1)),
                .Description = descriptions(1),
                .OwnerId = ownerIds(1),
                .LabelId = IssuePriority.Medium,
                .Start = GetTime(9, 30),
                .[End] = GetTime(10, 30)
            })
            appointments.Add(New Appointment With {
                .Id = 2,
                .Subject = GetSubject(descriptions(2)),
                .Description = descriptions(2),
                .OwnerId = ownerIds(1),
                .LabelId = IssuePriority.Low,
                .Start = GetTime(11, 0),
                .[End] = GetTime(12, 0)
            })
            appointments.Add(New Appointment With {
                .Id = 3,
                .Subject = GetSubject(descriptions(3)),
                .Description = descriptions(3),
                .OwnerId = ownerIds(2),
                .LabelId = IssuePriority.High,
                .Start = GetTime(9, 30),
                .[End] = GetTime(12, 0)
            })
            Return appointments
        End Function
        Private Shared Function GetTime(hours As Integer, minutes As Integer) As Date
            Return Date.Today.AddHours(hours).AddMinutes(minutes)
        End Function
    End Class
End Namespace
