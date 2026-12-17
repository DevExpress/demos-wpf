Imports System
Imports System.Collections.Generic

Namespace GanttDemo.Examples
    Public Class BindResourcesWithoutLinksViewModel

        Private _Tasks As System.Collections.Generic.IEnumerable(Of GanttDemo.Examples.GanttDataItemWithResources), _Resources As System.Collections.Generic.IEnumerable(Of GanttDemo.Examples.GanttResourceItem)
        Public Sub New()
#Region "initialization"
            Dim startDate = Date.Now.Date.AddDays(3)
            Tasks = New List(Of GanttDataItemWithResources) From {
                New GanttDataItemWithResources With {
                    .StartDate = startDate,
                    .FinishDate = startDate + TimeSpan.FromDays(5),
                    .Name = "Market Analysis",
                    .ResourceIds = New List(Of Integer)() From {
                        1
                    }
                },
                New GanttDataItemWithResources With {
                    .Name = "Feature Planning",
                    .StartDate = startDate + TimeSpan.FromDays(5),
                    .FinishDate = startDate + TimeSpan.FromDays(9),
                    .ResourceIds = New List(Of Integer)() From {
                        1,
                        2
                    }
                },
                New GanttDataItemWithResources With {
                    .Name = "Feature 1",
                    .StartDate = startDate + TimeSpan.FromDays(9),
                    .FinishDate = startDate + TimeSpan.FromDays(16),
                                            .Children = {New GanttDataItemWithResources With {
                            .Name = "Implementation",
                            .StartDate = startDate + TimeSpan.FromDays(9),
                            .FinishDate = startDate + TimeSpan.FromDays(13),
                            .ResourceIds = New List(Of Integer)() From {
                            2
                        }
                                                }, New GanttDataItemWithResources With {
                            .Name = "Demos & Docs",
                            .StartDate = startDate + TimeSpan.FromDays(13),
                            .FinishDate = startDate + TimeSpan.FromDays(16),
                            .ResourceIds = New List(Of Integer)() From {
                            4,
                            2
                        }
                                            }}
                },
                New GanttDataItemWithResources With {
                    .Name = "Feature 2",
                    .StartDate = startDate + TimeSpan.FromDays(9),
                    .FinishDate = startDate + TimeSpan.FromDays(17),
                                            .Children = {New GanttDataItemWithResources With {
                            .Name = "Implementation",
                            .StartDate = startDate + TimeSpan.FromDays(9),
                            .FinishDate = startDate + TimeSpan.FromDays(13),
                            .ResourceIds = New List(Of Integer)() From {
                            2
                        }
                                                }, New GanttDataItemWithResources With {
                            .Name = "Demos & Docs",
                            .StartDate = startDate + TimeSpan.FromDays(13),
                            .FinishDate = startDate + TimeSpan.FromDays(17),
                            .ResourceIds = New List(Of Integer)() From {
                            4,
                            2
                        }
                                            }}
                },
                New GanttDataItemWithResources With {
                    .Name = "Feature 3",
                    .StartDate = startDate + TimeSpan.FromDays(16),
                    .FinishDate = startDate + TimeSpan.FromDays(19),
                                            .Children = {New GanttDataItemWithResources With {
                            .Name = "Implementation",
                            .StartDate = startDate + TimeSpan.FromDays(16),
                            .FinishDate = startDate + TimeSpan.FromDays(18),
                            .ResourceIds = New List(Of Integer)() From {
                            2
                        }
                                                }, New GanttDataItemWithResources With {
                            .Id = 10,
                            .Name = "Demos & Docs",
                            .StartDate = startDate + TimeSpan.FromDays(18),
                            .FinishDate = startDate + TimeSpan.FromDays(19),
                            .ResourceIds = New List(Of Integer)() From {
                            4,
                            2
                        }
                                            }}
                },
                New GanttDataItemWithResources With {
                    .Name = "Testing & Bug Fixing",
                    .StartDate = startDate + TimeSpan.FromDays(19),
                    .FinishDate = startDate + TimeSpan.FromDays(23),
                    .ResourceIds = New List(Of Integer)() From {
                        3,
                        2
                    }
                },
                New GanttDataItemWithResources With {
                    .Name = "Development finished",
                    .StartDate = startDate + TimeSpan.FromDays(23),
                    .FinishDate = startDate + TimeSpan.FromDays(23)
                }
            }

            Resources = New List(Of GanttResourceItem) From {
                New GanttResourceItem With {
                    .Name = "Management",
                    .Id = 1
                },
                New GanttResourceItem With {
                    .Name = "Developers",
                    .Id = 2
                },
                New GanttResourceItem With {
                    .Name = "Testers",
                    .Id = 3
                },
                New GanttResourceItem With {
                    .Name = "Technical Writers",
                    .Id = 4
                }
            }
#End Region
        End Sub

        Public Property Tasks As IEnumerable(Of GanttDataItemWithResources)
            Get
                Return _Tasks
            End Get
            Private Set(value As IEnumerable(Of GanttDataItemWithResources))
                _Tasks = value
            End Set
        End Property

        Public Property Resources As IEnumerable(Of GanttResourceItem)
            Get
                Return _Resources
            End Get
            Private Set(value As IEnumerable(Of GanttResourceItem))
                _Resources = value
            End Set
        End Property
    End Class

    Public Class GanttDataItemWithResources
        Inherits GanttDataItem
        Public Property ResourceIds As List(Of Integer)
    End Class

    Public Class GanttResourceItem
        Public Property Name As String
        Public Property Id As Integer
    End Class
End Namespace
