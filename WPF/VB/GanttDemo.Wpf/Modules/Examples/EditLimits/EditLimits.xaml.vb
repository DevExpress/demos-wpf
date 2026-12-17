Imports DevExpress.Mvvm
Imports DevExpress.Mvvm.DataAnnotations
Imports DevExpress.Mvvm.Gantt
Imports DevExpress.Utils
Imports DevExpress.Xpf.Gantt
Imports System
Imports System.Collections.Generic
Imports System.Windows.Controls
Imports System.Windows.Media

Namespace GanttDemo.Examples
    Public Partial Class EditLimits
        Inherits UserControl
        Public Sub New()
            InitializeComponent()
        End Sub
    End Class

    <POCOViewModel>
    Public Class EditLimitsViewModel

        Private _Tasks As System.Collections.Generic.IEnumerable(Of GanttDemo.Examples.LimitedGanttTask)
        Public Sub New()
#Region "initialization"
            Dim startDate = Date.Today
            Tasks = New List(Of LimitedGanttTask) From {
                New LimitedGanttTask With {
                    .StartDate = startDate,
                    .FinishDate = startDate.AddDays(1),
                    .Name = "Task 1",
                    .GreenRange = New DateTimeRange(startDate.AddDays(-2), startDate.AddDays(3)),
                    .YellowRange = New DateTimeRange(startDate.AddDays(-4), startDate.AddDays(5)),
                    .RedRange = New DateTimeRange(startDate.AddDays(-5), startDate.AddDays(6))
                },
                New LimitedGanttTask With {
                    .StartDate = startDate.AddDays(1),
                    .FinishDate = startDate.AddDays(2),
                    .Name = "Task 2",
                    .GreenRange = New DateTimeRange(startDate.AddDays(-1), startDate.AddDays(4)),
                    .YellowRange = New DateTimeRange(startDate.AddDays(-3), startDate.AddDays(6)),
                    .RedRange = New DateTimeRange(startDate.AddDays(-4), startDate.AddDays(7))
                },
                New LimitedGanttTask With {
                    .StartDate = startDate.AddDays(2),
                    .FinishDate = startDate.AddDays(3),
                    .Name = "Task 3",
                    .GreenRange = New DateTimeRange(startDate, startDate.AddDays(5)),
                    .YellowRange = New DateTimeRange(startDate.AddDays(-2), startDate.AddDays(7)),
                    .RedRange = New DateTimeRange(startDate.AddDays(-3), startDate.AddDays(8))
                }
            }
#End Region
        End Sub

        Public Property Tasks As IEnumerable(Of LimitedGanttTask)
            Get
                Return _Tasks
            End Get
            Private Set(value As IEnumerable(Of LimitedGanttTask))
                _Tasks = value
            End Set
        End Property
        Public Overridable Property Limits As IEnumerable(Of TaskLimit)

        Public Overridable Sub UpdateLimits(selectedTask As LimitedGanttTask)
            Limits = If(selectedTask Is Nothing, Nothing, New List(Of TaskLimit) From {
                New TaskLimit(selectedTask.GreenRange.Start, Colors.Lime),
                New TaskLimit(selectedTask.GreenRange.End, Colors.Lime),
                New TaskLimit(selectedTask.YellowRange.Start, Colors.Yellow),
                New TaskLimit(selectedTask.YellowRange.End, Colors.Yellow),
                New TaskLimit(selectedTask.RedRange.Start, Colors.Red),
                New TaskLimit(selectedTask.RedRange.End, Colors.Red)
            })
        End Sub
        Public Function StartDateChanging(startDate As Date, view As GanttView, node As GanttNode) As Date
            Return CType(node.Content, LimitedGanttTask).StartDateChanging(startDate, view, node.Duration)
        End Function
        Public Function StartDateChanged(startDate As Date, view As GanttView, node As GanttNode) As Date
            UpdateLimits(Nothing)
            Return CType(node.Content, LimitedGanttTask).StartDateChanged(startDate, view, node.Duration)
        End Function
    End Class

    Public Enum TaskState
        Red
        Yellow
        Green
    End Enum

    Public Class TaskLimit
        Inherits ImmutableObject
        Private ReadOnly limitField As Date
        Public ReadOnly Property Limit As Date
            Get
                Return limitField
            End Get
        End Property
        Private ReadOnly colorField As Color
        Public ReadOnly Property Color As Color
            Get
                Return colorField
            End Get
        End Property

        Public Sub New(limit As Date, color As Color)
            limitField = limit
            colorField = color
        End Sub
    End Class
#Region "!"
    Public Class LimitedGanttTask
        Inherits GanttTask
        Private editStateField As TaskState = TaskState.Green
        Public Property EditState As TaskState
            Get
                Return editStateField
            End Get
            Set(value As TaskState)
                If editStateField <> value Then
                    editStateField = value
                    RaisePropertyChanged("EditState")
                End If
            End Set
        End Property
        Private stateField As TaskState = TaskState.Green
        Public Property State As TaskState
            Get
                Return stateField
            End Get
            Set(value As TaskState)
                If stateField <> value Then
                    stateField = value
                    RaisePropertyChanged("State")
                End If
            End Set
        End Property

        Public Property GreenRange As DateTimeRange
        Public Property YellowRange As DateTimeRange
        Public Property RedRange As DateTimeRange

        Private Shared Function Max(value1 As Date, value2 As Date) As Date
            Return If(value1 > value2, value1, value2)
        End Function
        Private Shared Function Min(value1 As Date, value2 As Date) As Date
            Return If(value1 < value2, value1, value2)
        End Function
        Private Function GetTaskState(range As DateTimeRange) As TaskState
            Dim rangeStates = New Dictionary(Of DateTimeRange, TaskState)() From {
                {GreenRange, TaskState.Green},
                {YellowRange, TaskState.Yellow},
                {RedRange, TaskState.Red}
            }
            For Each rangeState In rangeStates
                If rangeState.Key.Contains(range) Then Return rangeState.Value
            Next
            Return TaskState.Red
        End Function
        Private Function UpdateState(startDate As Date, view As GanttView, duration As TimeSpan, setState As Action(Of TaskState)) As Date
            Dim finishDate = view.CalculateFinishDate(startDate, duration)
            Dim range = New DateTimeRange(startDate, finishDate)
            setState(GetTaskState(range))
            Return If(RedRange.Contains(range), startDate, Min(view.CalculateStartDate(RedRange.End, duration), Max(startDate, RedRange.Start)))
        End Function

        Public Function StartDateChanging(startDate As Date, view As GanttView, duration As TimeSpan) As Date
            Return UpdateState(startDate, view, duration, Sub(x) EditState = x)
        End Function
        Public Function StartDateChanged(startDate As Date, view As GanttView, duration As TimeSpan) As Date
            Return UpdateState(startDate, view, duration, Sub(x) State = x)
        End Function
    End Class
#End Region
End Namespace
