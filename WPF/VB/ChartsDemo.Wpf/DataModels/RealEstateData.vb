Imports System.Collections.Generic
Imports DevExpress.Data.Utils

Namespace ChartsDemo

    Public Module RealEstateData
        Private Function GenerateMonthlyData(randomSeek As Integer, min As Integer, max As Integer) As List(Of RealEstateDataMonthlyPoint)
            Dim rnd As NonCryptographicRandom = New NonCryptographicRandom(randomSeek)
            Dim list As List(Of RealEstateDataMonthlyPoint) = New List(Of RealEstateDataMonthlyPoint)()
            For i = 0 To 11
                list.Add(New RealEstateDataMonthlyPoint() With {
                    .Month = CType(i, Months).ToString(),
                    .Income = rnd.Next(min, max)
                })
            Next
            Return list
        End Function

        Public Function GetAnnualData() As List(Of RealEstateDataAnnualPoint)
            Dim rnd As NonCryptographicRandom = New NonCryptographicRandom(1)
            Dim list As List(Of RealEstateDataAnnualPoint) = New List(Of RealEstateDataAnnualPoint)()
            Dim currentYear = Date.Now.Year
            For year As Integer = currentYear - 3 To currentYear - 1
                list.Add(New RealEstateDataAnnualPoint() With {
                    .Employee = "Andrew Fuller",
                    .MonthlyData = GenerateMonthlyData(year + 4, rnd.Next(5000, 50000), rnd.Next(50000, 500000)),
                    .Year = year.ToString()
                })
                list.Add(New RealEstateDataAnnualPoint() With {
                    .Employee = "Anne Dodsworth",
                    .MonthlyData = GenerateMonthlyData(year + 5, rnd.Next(5000, 50000), rnd.Next(50000, 500000)),
                    .Year = year.ToString()
                })
                list.Add(New RealEstateDataAnnualPoint() With {
                    .Employee = "Margaret Peacock",
                    .MonthlyData = GenerateMonthlyData(year + 6, rnd.Next(5000, 50000), rnd.Next(50000, 500000)),
                    .Year = year.ToString()
                })
                list.Add(New RealEstateDataAnnualPoint() With {
                    .Employee = "Michael Suyama",
                    .MonthlyData = GenerateMonthlyData(year + 7, rnd.Next(5000, 50000), rnd.Next(50000, 500000)),
                    .Year = year.ToString()
                })
                list.Add(New RealEstateDataAnnualPoint() With {
                    .Employee = "Nancy Davolio",
                    .MonthlyData = GenerateMonthlyData(year + 8, rnd.Next(5000, 50000), rnd.Next(50000, 500000)),
                    .Year = year.ToString()
                })
                list.Add(New RealEstateDataAnnualPoint() With {
                    .Employee = "Robert King",
                    .MonthlyData = GenerateMonthlyData(year + 9, rnd.Next(5000, 50000), rnd.Next(50000, 500000)),
                    .Year = year.ToString()
                })
            Next
            Return list
        End Function
    End Module


    Public Class RealEstateDataAnnualPoint
        Public Property Employee As String
        Public Property Year As String
        Public ReadOnly Property Income As Double
            Get
                Dim sum = 0.0
                For Each point In MonthlyData
                    sum += point.Income
                Next
                Return sum
            End Get
        End Property
        Public Property MonthlyData As List(Of RealEstateDataMonthlyPoint)
    End Class


    Public Class RealEstateDataMonthlyPoint
        Public Property Month As String
        Public Property Income As Double
    End Class

End Namespace
