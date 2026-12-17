Imports System.Collections.Generic
Imports DevExpress.Data.Utils

Namespace ChartsDemo

    Public Class WebSitePerformanceIndicatorItem
        Public Property ReportDate As Date
        Public Property TrafficTime As Integer 's
        Public Property ResponseTime As Integer 'ms
        Public Property AveragePageLoadTime As Double 's
        Public Property MemoryUsage As Integer 'MB
        Public Property CPUUsage As Integer 'percent
        Public Property ClientErrors As Integer
        Public Property ServerErrors As Integer
        Public Property NewVisitors As Integer
        Public Property ReturnVisitors As Integer
    End Class


    Public Class WebSitePerformanceIndicator
        Private dataField As List(Of WebSitePerformanceIndicatorItem)
        Public ReadOnly Property Data As List(Of WebSitePerformanceIndicatorItem)
            Get
                If dataField Is Nothing Then dataField = GetData()
                Return dataField
            End Get
        End Property
        Private Function GetData() As List(Of WebSitePerformanceIndicatorItem)
            Dim data As List(Of WebSitePerformanceIndicatorItem) = New List(Of WebSitePerformanceIndicatorItem)()
            Dim lastDate = Date.Now.AddDays(-1)
            Dim random As NonCryptographicRandom = New NonCryptographicRandom(1)
            For i = 0 To 29
                Dim newVisitors = random.Next(18, 77)
                data.Add(New WebSitePerformanceIndicatorItem() With {
                    .ReportDate = lastDate.AddDays(-i),
                    .TrafficTime = random.Next(3, 12),
                    .ResponseTime = random.Next(40, 110),
                    .AveragePageLoadTime = random.NextDouble() * 3 + 0.5,
                    .MemoryUsage = random.Next(500, 2000),
                    .CPUUsage = random.Next(10, 77),
                    .ClientErrors = random.Next(2, 45),
                    .ServerErrors = random.Next(2, 7),
                    .NewVisitors = newVisitors,
                    .ReturnVisitors = random.Next(10, newVisitors)
                })
            Next
            Return data
        End Function
    End Class

End Namespace
