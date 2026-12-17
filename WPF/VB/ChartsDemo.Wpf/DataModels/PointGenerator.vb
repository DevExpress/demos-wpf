Imports System
Imports System.Collections.Generic
Imports DevExpress.Data.Utils

Namespace ChartsDemo
    Friend Class PointGenerator
        Const startValue As Double = 0

        Public Shared Function Generate() As List(Of SimpleDataPoint)
            Dim random1 As NonCryptographicRandom = New NonCryptographicRandom(2)
            Dim random2 As NonCryptographicRandom = New NonCryptographicRandom(3)
            Dim previousValue = startValue
            Dim list As List(Of SimpleDataPoint) = New List(Of SimpleDataPoint)() From {
                New SimpleDataPoint(0, previousValue)
            }
            Dim x As Double = -2000
            While x < 2000
                Dim value = previousValue + random1.Next(-98, 100)
                Dim pointValue = value - 3000
                list.Add(New SimpleDataPoint(x, pointValue))
                previousValue = value
                x += random2.NextDouble() * 3
            End While
            Return list
        End Function

        Public Shared Function GenerateCluster(random As NonCryptographicRandom, xPlus As Integer, xMinus As Integer, yPlus As Integer, yMinus As Integer, count As Integer) As IEnumerable(Of NumericPoint)
            Dim points As List(Of NumericPoint) = New List(Of NumericPoint)()
            Dim deltaX = xMinus - xPlus
            Dim deltaY = yMinus - yPlus
            Dim centerX = xMinus \ 2 + xPlus \ 2
            Dim centerY = yMinus \ 2 + yPlus \ 2
            For i = 0 To count - 1
                Dim half = i \ 2 + 1
                Dim ratio = Math.Max(2.1, count / half)
                Dim xOffset As Integer = deltaX / ratio
                Dim yOffset As Integer = deltaY / ratio
                Dim delta = xMinus - xOffset - centerX
                Dim rx, ry As Integer
                Do
                    rx = random.Next(xPlus + xOffset, xMinus - xOffset)
                    ry = random.Next(yPlus + yOffset, yMinus - yOffset)
                Loop While delta * delta < Math.Pow(centerX - rx, 2) + Math.Pow(centerY - ry, 2)
                points.Add(New NumericPoint(rx, ry))
            Next
            Return points
        End Function
    End Class
End Namespace
