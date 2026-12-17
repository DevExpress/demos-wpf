Imports System
Imports System.Collections.Generic

Namespace GanttDemo
    Public Module DateTimeHelper
        Public Iterator Function GetHolidays(startDate As Date, endDate As Date) As IEnumerable(Of Date)
            If startDate > endDate Then Return

            Dim [date] = startDate.Date
            While [date] <= endDate
                If IsUSHoliday([date]) Then Yield [date]
                [date] = [date].AddDays(1)
            End While
        End Function
        Private Function IsUSHoliday([date] As Date) As Boolean
            Dim nthWeekDay As Integer = Math.Ceiling([date].Day / 7.0R)
            Dim dayName = [date].DayOfWeek
            Dim isThursday = dayName = DayOfWeek.Thursday
            Dim isFriday = dayName = DayOfWeek.Friday
            Dim isMonday = dayName = DayOfWeek.Monday
            Dim isWeekend = dayName = DayOfWeek.Saturday OrElse dayName = DayOfWeek.Sunday

            ' New Years Day (Jan 1, or preceding Friday/following Monday if weekend)
            If [date].Month = 12 AndAlso [date].Day = 31 AndAlso isFriday OrElse [date].Month = 1 AndAlso [date].Day = 1 AndAlso Not isWeekend OrElse [date].Month = 1 AndAlso [date].Day = 2 AndAlso isMonday Then Return True

            ' MLK day (3rd monday in January)
            If [date].Month = 1 AndAlso isMonday AndAlso nthWeekDay = 3 Then Return True

            ' President’s Day (3rd Monday in February)
            If [date].Month = 2 AndAlso isMonday AndAlso nthWeekDay = 3 Then Return True

            ' Memorial Day (Last Monday in May)
            If [date].Month = 5 AndAlso isMonday AndAlso [date].AddDays(7).Month = 6 Then Return True

            ' Independence Day (July 4, or preceding Friday/following Monday if weekend)
            If [date].Month = 7 AndAlso [date].Day = 3 AndAlso isFriday OrElse [date].Month = 7 AndAlso [date].Day = 4 AndAlso Not isWeekend OrElse [date].Month = 7 AndAlso [date].Day = 5 AndAlso isMonday Then Return True

            ' Labor Day (1st Monday in September)
            If [date].Month = 9 AndAlso isMonday AndAlso nthWeekDay = 1 Then Return True

            ' Columbus Day (2nd Monday in October)
            If [date].Month = 10 AndAlso isMonday AndAlso nthWeekDay = 2 Then Return True

            ' Veteran’s Day (November 11, or preceding Friday/following Monday if weekend))
            If [date].Month = 11 AndAlso [date].Day = 10 AndAlso isFriday OrElse [date].Month = 11 AndAlso [date].Day = 11 AndAlso Not isWeekend OrElse [date].Month = 11 AndAlso [date].Day = 12 AndAlso isMonday Then Return True

            ' Thanksgiving Day (4th Thursday in November)
            If [date].Month = 11 AndAlso isThursday AndAlso nthWeekDay = 4 Then Return True

            ' Christmas Day (December 25, or preceding Friday/following Monday if weekend))
            If [date].Month = 12 AndAlso [date].Day = 24 AndAlso isFriday OrElse [date].Month = 12 AndAlso [date].Day = 25 AndAlso Not isWeekend OrElse [date].Month = 12 AndAlso [date].Day = 26 AndAlso isMonday Then Return True

            Return False
        End Function
    End Module
End Namespace
