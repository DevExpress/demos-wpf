Imports System
Imports System.Collections.Generic
Imports DevExpress.Data.Utils

Namespace ChartsDemo

    Friend Module Random3DDataGenerator
        Public Function Generate() As List(Of Simple3dDataPoint)
            Dim rnd As NormalRandom = New NormalRandom(1)
            Dim list As List(Of Simple3dDataPoint) = New List(Of Simple3dDataPoint)(3000)
            For i = 0 To 2
                Dim centerX As Double = 35 * (2 - i)
                Dim centerY As Double = 40 * i
                Dim centerZ As Double = 20
                For j = 0 To 99
                    Dim x As Double = centerX + (rnd.NextDouble() - 0.5) * 10
                    Dim y As Double = centerY + (rnd.NextDouble() - 0.5) * 15
                    Dim z As Double = centerZ + (rnd.NextDouble() - 0.5) * 15
                    list.Add(New Simple3dDataPoint() With {
                        .Series = "Series " & i.ToString(),
                        .X = x,
                        .Y = y,
                        .Value = z
                    })
                Next
            Next
            Return list
        End Function
    End Module


    Friend Class NormalRandom
        Private ReadOnly rnd As NonCryptographicRandom

        Public Sub New(seek As Integer)
            rnd = New NonCryptographicRandom(seek)
        End Sub

        Public Function NextDouble() As Double
            Dim u1 As Double = 1.0 - rnd.NextDouble()
            Dim u2 As Double = 1.0 - rnd.NextDouble()
            Return Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Sin(2.0 * Math.PI * u2)
        End Function
    End Class


    Friend Class Simple3dDataPoint
        Public Property Series As String
        Public Property X As Double
        Public Property Y As Double
        Public Property Value As Double
    End Class

End Namespace
