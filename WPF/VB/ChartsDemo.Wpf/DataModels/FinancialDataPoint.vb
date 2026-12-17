
Namespace ChartsDemo
    Public Class FinancialDataPoint
        Public Property DateTimeStamp As Date
        Public Property Low As Double
        Public Property High As Double
        Public Property Open As Double
        Public Property Close As Double
        Public Property Volume As Double
        Public ReadOnly Property IsEmpty As Boolean
            Get
                Return DateTimeStamp.Equals(New Date())
            End Get
        End Property

        Public Sub New()
        End Sub
        Public Sub New([date] As Date, open As Double, high As Double, low As Double, close As Double, volume As Double)
            DateTimeStamp = [date]
            Me.Low = low
            Me.High = high
            Me.Open = open
            Me.Close = close
            Me.Volume = volume
        End Sub
    End Class
End Namespace
