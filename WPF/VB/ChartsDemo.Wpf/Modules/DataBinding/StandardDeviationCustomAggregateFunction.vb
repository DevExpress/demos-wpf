Imports System
Imports System.Linq
Imports DevExpress.Xpf.Charts

Namespace ChartsDemo

    Friend Class StandardDeviationCustomAggregateFunction
        Inherits CustomAggregateFunction
        Public Overrides Function ToString() As String
            Return "StdDev (Custom)"
        End Function

        Public Overrides Function Calculate(groupInfo As GroupInfo) As Double()
            Dim sum = 0.0
            For Each value In groupInfo.Values1
                sum += value
            Next
            Dim len As Integer = groupInfo.Values1.Count()
            Dim averageAmount = sum / len
            Dim standardDeviationSquareSum = 0.0
            For Each value In groupInfo.Values1
                Dim deviation = value - averageAmount
                standardDeviationSquareSum += deviation * deviation
            Next
            Dim stdDev = Math.Sqrt(standardDeviationSquareSum / len)
            Return New Double(0) {stdDev}
        End Function
    End Class

End Namespace
