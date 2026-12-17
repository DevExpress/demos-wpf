Imports System
Imports System.Collections.Generic

Namespace GanttDemo.Examples
    Public Class BindToDataViewModel

        Private _Tasks As System.Collections.Generic.IEnumerable(Of GanttDemo.Examples.GanttDataItem), _Links As System.Collections.Generic.IEnumerable(Of GanttDemo.Examples.GanttDataLink)
        Public Sub New()
#Region "initialization"
            Dim startDate = Date.Now.Date.AddDays(3)
            Tasks = New List(Of GanttDataItem) From {
                New GanttDataItem With {
                    .Id = 0,
                    .StartDate = startDate,
                    .FinishDate = startDate + TimeSpan.FromDays(5),
                    .Progress = 1,
                    .Name = "Market Analysis"
                },
                New GanttDataItem With {
                    .Id = 1,
                    .Name = "Feature Planning",
                    .StartDate = startDate + TimeSpan.FromDays(5),
                    .FinishDate = startDate + TimeSpan.FromDays(9),
                    .Progress = 1
                },
                New GanttDataItem With {
                    .Id = 2,
                    .Name = "Feature 1",
                    .StartDate = startDate + TimeSpan.FromDays(9),
                    .FinishDate = startDate + TimeSpan.FromDays(16),
                                            .Children = {New GanttDataItem With {
                            .Id = 3,
                            .Name = "Implementation",
                            .StartDate = startDate + TimeSpan.FromDays(9),
                            .FinishDate = startDate + TimeSpan.FromDays(13),
                            .Progress = 1
                                                }, New GanttDataItem With {
                            .Id = 4,
                            .Name = "Demos & Docs",
                            .StartDate = startDate + TimeSpan.FromDays(13),
                            .FinishDate = startDate + TimeSpan.FromDays(16),
                            .Progress = 1
                                            }}
                },
                New GanttDataItem With {
                    .Id = 5,
                    .Name = "Feature 2",
                    .StartDate = startDate + TimeSpan.FromDays(9),
                    .FinishDate = startDate + TimeSpan.FromDays(17),
                    .Progress = 0.85,
                                            .Children = {New GanttDataItem With {
                            .Id = 6,
                            .Name = "Implementation",
                            .StartDate = startDate + TimeSpan.FromDays(9),
                            .FinishDate = startDate + TimeSpan.FromDays(13),
                            .Progress = 1
                                                }, New GanttDataItem With {
                            .Id = 7,
                            .Name = "Demos & Docs",
                            .StartDate = startDate + TimeSpan.FromDays(13),
                            .FinishDate = startDate + TimeSpan.FromDays(17),
                            .Progress = 0.7
                                            }}
                },
                New GanttDataItem With {
                    .Id = 8,
                    .Name = "Feature 3",
                    .StartDate = startDate + TimeSpan.FromDays(16),
                    .FinishDate = startDate + TimeSpan.FromDays(19),
                    .Progress = 0.4,
                                            .Children = {New GanttDataItem With {
                            .Id = 9,
                            .Name = "Implementation",
                            .StartDate = startDate + TimeSpan.FromDays(16),
                            .FinishDate = startDate + TimeSpan.FromDays(18),
                            .Progress = 0.8
                                                }, New GanttDataItem With {
                            .Id = 10,
                            .Name = "Demos & Docs",
                            .StartDate = startDate + TimeSpan.FromDays(18),
                            .FinishDate = startDate + TimeSpan.FromDays(19),
                            .Progress = 0
                                            }}
                },
                New GanttDataItem With {
                    .Id = 11,
                    .Name = "Testing & Bug Fixing",
                    .StartDate = startDate + TimeSpan.FromDays(19),
                    .FinishDate = startDate + TimeSpan.FromDays(23)
                },
                New GanttDataItem With {
                    .Id = 12,
                    .Name = "Development finished",
                    .StartDate = startDate + TimeSpan.FromDays(23),
                    .FinishDate = startDate + TimeSpan.FromDays(23)
                }
            }
            Links = New List(Of GanttDataLink) From {
                New GanttDataLink(0, 1),
                New GanttDataLink(1, 3),
                New GanttDataLink(3, 4),
                New GanttDataLink(4, 9),
                New GanttDataLink(9, 10),
                New GanttDataLink(10, 11),
                New GanttDataLink(1, 6),
                New GanttDataLink(6, 7),
                New GanttDataLink(7, 11),
                New GanttDataLink(11, 12)
            }
#End Region
        End Sub

        Public Property Tasks As IEnumerable(Of GanttDataItem)
            Get
                Return _Tasks
            End Get
            Private Set(value As IEnumerable(Of GanttDataItem))
                _Tasks = value
            End Set
        End Property

        Public Property Links As IEnumerable(Of GanttDataLink)
            Get
                Return _Links
            End Get
            Private Set(value As IEnumerable(Of GanttDataLink))
                _Links = value
            End Set
        End Property
    End Class

    Public Class GanttDataItem
        Public Property StartDate As Date
        Public Property FinishDate As Date
        Public Property Id As Integer
        Public Property Name As String
        Public Property Progress As Double
        Public Property Children As IEnumerable(Of GanttDataItem)
    End Class

    Public Class GanttDataLink
        Private _SourceTaskId As Integer, _TargetTaskId As Integer
        Public Sub New(sourceId As Integer, targetId As Integer)
            SourceTaskId = sourceId
            TargetTaskId = targetId
        End Sub

        Public Property SourceTaskId As Integer
            Get
                Return _SourceTaskId
            End Get
            Private Set(value As Integer)
                _SourceTaskId = value
            End Set
        End Property

        Public Property TargetTaskId As Integer
            Get
                Return _TargetTaskId
            End Get
            Private Set(value As Integer)
                _TargetTaskId = value
            End Set
        End Property
    End Class
End Namespace
