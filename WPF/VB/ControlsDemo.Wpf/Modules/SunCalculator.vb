Imports System

Namespace ControlsDemo
    Public Module SunCalculatior
        '_ Algorithm source:
        '_ Almanac for Computers, 1990
        '_ published by Nautical Almanac Office
        '_ United States Naval Observatory
        '_ Washington, DC 20392

        Const Zenith As Double = 90.83

        Public Function SunRise([date] As Date, utcOffset As Double, lat As Double, lon As Double) As Date?
            Return Calculate([date], utcOffset, lat, lon, True)
        End Function
        Public Function SunSet([date] As Date, utcOffset As Double, lat As Double, lon As Double) As Date?
            Return Calculate([date], utcOffset, lat, lon, False)
        End Function
        Private Function Calculate([date] As Date, utcOffset As Double, lat As Double, lon As Double, rise As Boolean) As Date?
            Dim N = [date].DayOfYear

            Dim lonHour = lon / 15.0

            Dim t = If(rise, N + (6.0 - lonHour) / 24.0, N + (18.0 - lonHour) / 24.0)

            Dim M = 0.9856 * t - 3.289

            Dim L = M + 1.916 * Math.Sin(DegToRad(M)) + 0.020 * Math.Sin(DegToRad(2.0 * M)) + 282.634
            L = ToRange(L, 0, 360)

            Dim RA = RadToDeg(Math.Atan(0.91764 * Math.Tan(DegToRad(L))))
            RA = ToRange(RA, 0, 360)

            Dim Lquadrant = Math.Floor(L / 90.0) * 90.0
            Dim RAquadrant = Math.Floor(RA / 90.0) * 90.0
            RA = RA + (Lquadrant - RAquadrant)

            RA = RA / 15.0

            Dim sinDec = 0.39782 * Math.Sin(DegToRad(L))
            Dim cosDec = Math.Cos(Math.Asin(sinDec))

            Dim cosH = (Math.Cos(DegToRad(Zenith)) - sinDec * Math.Sin(DegToRad(lat))) / (cosDec * Math.Cos(DegToRad(lat)))

            If cosH > 1.0 OrElse cosH < -1.0 Then Return Nothing

            Dim H = If(rise, 360.0 - RadToDeg(Math.Acos(cosH)), RadToDeg(Math.Acos(cosH)))

            H = H / 15.0

            Dim _T = H + RA - 0.06571 * t - 6.622

            Dim UT = _T - lonHour

            UT += utcOffset

            UT = ToRange(UT, 0, 24)

            Return [date].Date.AddSeconds(Math.Round(UT * 3600.0))
        End Function
        Private Function DegToRad(angle As Double) As Double
            Return angle * Math.PI / 180.0
        End Function
        Private Function RadToDeg(angle As Double) As Double
            Return angle * 180.0 / Math.PI
        End Function
        Private Function ToRange(value As Double, min As Double, max As Double) As Double
            Dim range = max - min
            While value < min
                value += range
            End While
            While value >= max
                value -= range
            End While
            Return value
        End Function
    End Module
End Namespace
