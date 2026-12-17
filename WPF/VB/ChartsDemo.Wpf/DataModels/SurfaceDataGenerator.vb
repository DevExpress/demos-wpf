Imports System
Imports System.Collections.Generic
Imports System.Windows.Media.Media3D

Namespace ChartsDemo
    Public Module SurfaceDataGenerator
        Public Function Generate() As List(Of Point3D)
            Dim points As List(Of Point3D) = New List(Of Point3D)()
            Dim j = -25.0

            While j < 25.0
                Dim i = -15.0

                While i < 15.0
                    Dim x = 2 + i + Math.Sin(j / 4.0) * 6
                    Dim y = 1 + j + Math.Cos(i / 4.0)
                    Dim z = 5.5 * Math.Sin(i / 3.0) * Math.Sin(j / 3.0)
                    points.Add(New Point3D(x, y, z))
                    i += 0.75
                End While

                j += 0.75
            End While
            Return points
        End Function
    End Module
End Namespace
