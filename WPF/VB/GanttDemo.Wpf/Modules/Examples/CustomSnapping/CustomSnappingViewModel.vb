Imports DevExpress.Mvvm.Gantt
Imports System
Imports System.Collections.Generic

Namespace GanttDemo.Examples
    Public Class CustomSnappingViewModel

        Private _Tasks As System.Collections.Generic.IEnumerable(Of DevExpress.Mvvm.Gantt.GanttTask)
        Public Sub New()
#Region "initialization"
            Dim startDate = Date.Today
            Tasks = New List(Of GanttTask) From {
                New GanttTask With {
                    .StartDate = startDate,
                    .FinishDate = startDate.AddHours(5).AddMinutes(45),
                    .Name = "Night Light"
                },
                New GanttTask With {
                    .StartDate = startDate.AddHours(6).AddMinutes(45),
                    .FinishDate = startDate.AddHours(7),
                    .Name = "Teapot"
                },
                New GanttTask With {
                    .StartDate = startDate.AddHours(8),
                    .FinishDate = startDate.AddHours(12),
                    .Name = "PC"
                },
                New GanttTask With {
                    .StartDate = startDate.AddHours(13),
                    .FinishDate = startDate.AddHours(17),
                    .Name = "Notebook"
                },
                New GanttTask With {
                    .StartDate = startDate.AddHours(18),
                    .FinishDate = startDate.AddHours(22),
                    .Name = "TV"
                },
                New GanttTask With {
                    .StartDate = startDate.AddHours(19),
                    .FinishDate = startDate.AddDays(1),
                    .Name = "Light"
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
        Public Shared ReadOnly Property SnapUnit As TimeSpan
            Get
                Return TimeSpan.FromMinutes(15)
            End Get
        End Property
    End Class
End Namespace
