Imports DevExpress.Mvvm.Gantt
Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Windows.Media

Namespace GanttDemo.Examples
    Public Class TaskColorByResourceViewModel

        Private _Tasks As System.Collections.Generic.IEnumerable(Of DevExpress.Mvvm.Gantt.GanttTask), _Resources As System.Collections.Generic.IEnumerable(Of DevExpress.Mvvm.Gantt.GanttResource)
        Public Sub New()
#Region "initialization"
            Dim startDate = Date.Now.Date.AddDays(3)
            Tasks = New List(Of GanttTask) From {
                New GanttTask With {
                    .Id = 0,
                    .StartDate = startDate,
                    .FinishDate = startDate + TimeSpan.FromDays(5),
                    .Name = "Market Analysis",
                    .ResourceLinks = New ObservableCollection(Of GanttResourceLink)() From {
                        New GanttResourceLink() With {
                            .ResourceId = 1
                        }
                    }
                },
                New GanttTask With {
                    .Id = 1,
                    .Name = "Feature Planning",
                    .StartDate = startDate + TimeSpan.FromDays(5),
                    .FinishDate = startDate + TimeSpan.FromDays(9),
                    .ResourceLinks = New ObservableCollection(Of GanttResourceLink)() From {
                        New GanttResourceLink() With {
                            .ResourceId = 1
                        }
                    },
                    .PredecessorLinks = New ObservableCollection(Of GanttPredecessorLink)() From {
                        New GanttPredecessorLink() With {
                            .PredecessorTaskId = 0
                        }
                    }
                },
                New GanttTask With {
                    .Id = 2,
                    .Name = "Feature 1",
                    .StartDate = startDate + TimeSpan.FromDays(9),
                    .FinishDate = startDate + TimeSpan.FromDays(16)
                },
                New GanttTask With {
                    .Id = 3,
                    .ParentId = 2,
                    .Name = "Implementation",
                    .StartDate = startDate + TimeSpan.FromDays(9),
                    .FinishDate = startDate + TimeSpan.FromDays(13),
                    .ResourceLinks = New ObservableCollection(Of GanttResourceLink)() From {
                        New GanttResourceLink() With {
                            .ResourceId = 2
                        }
                    },
                    .PredecessorLinks = New ObservableCollection(Of GanttPredecessorLink)() From {
                        New GanttPredecessorLink() With {
                            .PredecessorTaskId = 1
                        }
                    }
                },
                New GanttTask With {
                    .Id = 4,
                    .ParentId = 2,
                    .Name = "Demos & Docs",
                    .StartDate = startDate + TimeSpan.FromDays(13),
                    .FinishDate = startDate + TimeSpan.FromDays(16),
                    .ResourceLinks = New ObservableCollection(Of GanttResourceLink)() From {
                        New GanttResourceLink() With {
                            .ResourceId = 4
                        }
                    },
                    .PredecessorLinks = New ObservableCollection(Of GanttPredecessorLink)() From {
                        New GanttPredecessorLink() With {
                            .PredecessorTaskId = 3
                        }
                    }
                },
                New GanttTask With {
                    .Id = 5,
                    .Name = "Feature 2",
                    .StartDate = startDate + TimeSpan.FromDays(9),
                    .FinishDate = startDate + TimeSpan.FromDays(17)
                },
                New GanttTask With {
                    .Id = 6,
                    .ParentId = 5,
                    .Name = "Implementation",
                    .StartDate = startDate + TimeSpan.FromDays(9),
                    .FinishDate = startDate + TimeSpan.FromDays(13),
                    .ResourceLinks = New ObservableCollection(Of GanttResourceLink)() From {
                        New GanttResourceLink() With {
                            .ResourceId = 2
                        }
                    },
                    .PredecessorLinks = New ObservableCollection(Of GanttPredecessorLink)() From {
                        New GanttPredecessorLink() With {
                            .PredecessorTaskId = 1
                        }
                    }
                },
                New GanttTask With {
                    .Id = 7,
                    .ParentId = 5,
                    .Name = "Demos & Docs",
                    .StartDate = startDate + TimeSpan.FromDays(13),
                    .FinishDate = startDate + TimeSpan.FromDays(17),
                    .ResourceLinks = New ObservableCollection(Of GanttResourceLink)() From {
                        New GanttResourceLink() With {
                            .ResourceId = 4
                        }
                    },
                    .PredecessorLinks = New ObservableCollection(Of GanttPredecessorLink)() From {
                        New GanttPredecessorLink() With {
                            .PredecessorTaskId = 6
                        }
                    }
                },
                New GanttTask With {
                    .Id = 8,
                    .Name = "Feature 3",
                    .StartDate = startDate + TimeSpan.FromDays(16),
                    .FinishDate = startDate + TimeSpan.FromDays(19)
                },
                New GanttTask With {
                    .Id = 9,
                    .ParentId = 8,
                    .Name = "Implementation",
                    .StartDate = startDate + TimeSpan.FromDays(16),
                    .FinishDate = startDate + TimeSpan.FromDays(18),
                    .ResourceLinks = New ObservableCollection(Of GanttResourceLink)() From {
                        New GanttResourceLink() With {
                            .ResourceId = 2
                        }
                    },
                    .PredecessorLinks = New ObservableCollection(Of GanttPredecessorLink)() From {
                        New GanttPredecessorLink() With {
                            .PredecessorTaskId = 4
                        }
                    }
                },
                New GanttTask With {
                    .Id = 10,
                    .ParentId = 8,
                    .Name = "Demos & Docs",
                    .StartDate = startDate + TimeSpan.FromDays(18),
                    .FinishDate = startDate + TimeSpan.FromDays(19),
                    .ResourceLinks = New ObservableCollection(Of GanttResourceLink)() From {
                        New GanttResourceLink() With {
                            .ResourceId = 4
                        }
                    },
                    .PredecessorLinks = New ObservableCollection(Of GanttPredecessorLink)() From {
                        New GanttPredecessorLink() With {
                            .PredecessorTaskId = 9
                        }
                    }
                },
                New GanttTask With {
                    .Id = 11,
                    .Name = "Testing & Bug Fixing",
                    .StartDate = startDate + TimeSpan.FromDays(19),
                    .FinishDate = startDate + TimeSpan.FromDays(23),
                    .ResourceLinks = New ObservableCollection(Of GanttResourceLink)() From {
                        New GanttResourceLink() With {
                            .ResourceId = 3
                        }
                    },
                    .PredecessorLinks = New ObservableCollection(Of GanttPredecessorLink)() From {
                        New GanttPredecessorLink() With {
                            .PredecessorTaskId = 7
                        },
                        New GanttPredecessorLink() With {
                            .PredecessorTaskId = 10
                        }
                    }
                },
                New GanttTask With {
                    .Id = 12,
                    .Name = "Development finished",
                    .StartDate = startDate + TimeSpan.FromDays(23),
                    .FinishDate = startDate + TimeSpan.FromDays(23),
                    .PredecessorLinks = New ObservableCollection(Of GanttPredecessorLink)() From {
                        New GanttPredecessorLink() With {
                            .PredecessorTaskId = 11
                        }
                    }
                }
            }

            Resources = New List(Of GanttResource) From {
                New GanttResource With {
                    .Name = "Management",
                    .Id = 1,
                    .Color = Colors.Green
                },
                New GanttResource With {
                    .Name = "Developers",
                    .Id = 2,
                    .Color = Colors.Red
                },
                New GanttResource With {
                    .Name = "Testers",
                    .Id = 3,
                    .Color = Colors.Purple
                },
                New GanttResource With {
                    .Name = "Technical Writers",
                    .Id = 4,
                    .Color = Colors.Navy
                }
            }
#End Region
        End Sub

        Public Property Tasks As IEnumerable(Of GanttTask)
            Get
                Return _Tasks
            End Get
            Private Set(value As IEnumerable(Of GanttTask))
                _Tasks = value
            End Set
        End Property

        Public Property Resources As IEnumerable(Of GanttResource)
            Get
                Return _Resources
            End Get
            Private Set(value As IEnumerable(Of GanttResource))
                _Resources = value
            End Set
        End Property
    End Class
End Namespace
