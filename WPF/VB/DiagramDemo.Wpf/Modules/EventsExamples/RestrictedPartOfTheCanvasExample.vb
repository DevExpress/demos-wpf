Imports System
Imports System.Windows
Imports System.Windows.Media
Imports DevExpress.Xpf.Diagram

Namespace DiagramDemo
    Public Module RestrictedPartOfTheCanvasExample
        Public Function Run() As FrameworkElement
            Dim diagram = New DiagramControl() With {
                .PageSize = New Size(400, 300)
            }
            AddHandler diagram.Loaded, Sub(s, e) diagram.FitToPage()
            Dim restrictedPartMarker As DiagramShape = New DiagramShape() With {
                .Position = New Point(180, 50),
                .Width = 180,
                .Height = 200,
                .StrokeDashArray = New DoubleCollection({8R, 8R}),
                .Stroke = New SolidColorBrush(Color.FromRgb(&HC8, &H14, &H14)),
                .Background = Brushes.Transparent,
                .StrokeThickness = 3
            }
            restrictedPartMarker.CanMove = CSharpImpl.__Assign(restrictedPartMarker.CanSelect, CSharpImpl.__Assign(restrictedPartMarker.CanResize, CSharpImpl.__Assign(restrictedPartMarker.CanRotate, False)))
            '_ Code Example Start
            '_ Each time the end-user tries to move a diagram item, the ItemsMoving event is raised.
            '_ The following implementation prevents items from being moved in a certain area of the canvas.

            AddHandler diagram.ItemsMoving, Sub(sender, e)
                                                For Each c In e.Items
                                                    Dim x1 = restrictedPartMarker.Position.X - c.Item.Width
                                                    Dim x2 = restrictedPartMarker.Position.X + restrictedPartMarker.Width
                                                    Dim y1 = restrictedPartMarker.Position.Y - c.Item.Height
                                                    Dim y2 = restrictedPartMarker.Position.Y + restrictedPartMarker.Height
                                                    If c.NewDiagramPosition.X > x1 AndAlso c.NewDiagramPosition.X < x2 AndAlso c.NewDiagramPosition.Y > y1 AndAlso c.NewDiagramPosition.Y < y2 Then
                                                        Dim coercedX = If(c.NewDiagramPosition.X - x1 < (x2 - x1) / 2R, x1, x2)
                                                        Dim coercedY = If(c.NewDiagramPosition.Y - y1 < (y2 - y1) / 2R, y1, y2)
                                                        If Math.Abs(coercedX - c.NewDiagramPosition.X) < Math.Abs(coercedY - c.NewDiagramPosition.Y) Then
                                                            c.NewDiagramPosition = New Point(coercedX, c.NewDiagramPosition.Y)
                                                        Else
                                                            c.NewDiagramPosition = New Point(c.NewDiagramPosition.X, coercedY)
                                                        End If
                                                    End If
                                                Next
                                            End Sub

            Dim item = New DiagramShape() With {
                .Position = New Point(50, 100),
                .Width = 100,
                .Height = 100,
                .CanRotate = False,
                .CanResize = False
            }
            diagram.Items.Add(item)
            diagram.Items.Add(restrictedPartMarker)
            diagram.SelectItem(item)
            '_ Code Example End
            Return diagram
        End Function

        Private Class CSharpImpl
            <Obsolete("Please refactor calling code to use normal Visual Basic assignment")>
            Shared Function __Assign(Of T)(ByRef target As T, value As T) As T
                target = value
                Return value
            End Function
        End Class
    End Module
End Namespace
