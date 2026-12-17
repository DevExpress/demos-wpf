Imports System
Imports System.Windows
Imports DevExpress.Xpf.Diagram

Namespace DiagramDemo
    Public Module DrawCircleExample
        Public Function Run() As FrameworkElement
            Dim diagram As DiagramControl = New DiagramControl() With {
                .PageSize = New Size(400, 300)
            }
            AddHandler diagram.Loaded, Sub(s, e) diagram.FitToPage()
            '_ Code Example Start
            '_ Each time the end-user tries to draw a diagram item, the ItemDrawing event is raised.
            '_ The following implementation constrains the drawing tool to draw regular polygons (a circle in case of the Ellipse tool selected by default).

            AddHandler diagram.ItemDrawing, Sub(sender, e)
                                                Dim width = e.EndPosition.X - e.StartPosition.X
                                                Dim height = e.EndPosition.Y - e.StartPosition.Y
                                                If Math.Abs(height) > Math.Abs(width) Then
                                                    e.EndPosition = New Point(e.StartPosition.X + Math.Sign(width) * Math.Abs(height), e.EndPosition.Y)
                                                Else
                                                    e.EndPosition = New Point(e.EndPosition.X, e.StartPosition.Y + Math.Sign(height) * Math.Abs(width))
                                                End If
                                            End Sub

            diagram.ActiveTool = diagram.EllipseTool
            '_ Code Example End
            Return diagram
        End Function
    End Module
End Namespace
