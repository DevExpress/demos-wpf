Imports System
Imports System.Collections.Generic

Namespace DevExpress.Demos.DayAndNightLineCalculator
    Public Module DayAndNightLineCalculator
        Private Function CalculateCoordinates(mjt As Double, t0 As Double, eclipticalCoords As Double()) As Double()
            Dim x = eclipticalCoords(0)
            Dim y = eclipticalCoords(1)
            Dim z = eclipticalCoords(2)

            Dim a1 = 24110.54841
            Dim a2 = 8640184.812
            Dim a3 = 0.093104
            Dim a4 = 0.0000062
            Dim s0 = a1 + a2 * t0 + a3 * t0 * t0 - a4 * t0 * t0 * t0
            Dim nSec = (mjt - CInt(mjt)) * 86400.0
            Dim ut1 = nSec * 366.2422 / 365.2422
            s0 = Degree2Rad((s0 + ut1) / 3600.0 * 15.0 Mod 360.0)
            Dim x0 = Math.Cos(s0) * x + Math.Sin(s0) * y
            Dim y0 = -Math.Sin(s0) * x + Math.Cos(s0) * y
            Dim result = New Double(2) {}
            result(0) = Rad2Degree(Math.Atan2(y0, x0))
            result(1) = Rad2Degree(Math.Atan2(z, Math.Sqrt(x0 * x0 + y0 * y0)))
            result(2) = z
            Return result
        End Function
        Private Function CalcJulianDateTime(dt As Date, ut As Double) As Double
            Dim mon As Double = If(dt.Month > 2, dt.Month, dt.Month + 12)
            Dim yr As Double = If(dt.Month > 2, dt.Year, dt.Year - 1)
            Dim var = 365.0 * yr - 679004.0
            Dim b As Double = CInt(yr / 400) - CInt(yr / 100) + CInt(yr / 4)
            Dim res = var + b + CInt(306001.0 * (mon + 1) / 10000) + dt.Day
            Return res + ut / 24.0
        End Function
        Private Function CalculateSunEclipticalCoordinates(ut As Double, t0 As Double) As Double()
            Dim m = (357.528 + 35999.05 * t0 + 0.04107 * ut) Mod 360.0
            Dim l = 280.46 + 36000.772 * t0 + 0.04107 * ut
            l = (l + (1.915 - 0.0048 * t0) * Math.Sin(Degree2Rad(m)) + 0.02 * Math.Sin(2.0 * Degree2Rad(m))) Mod 360
            Dim axisTilt = Degree2Rad(23.439281)
            Dim result = New Double(2) {}
            result(0) = Math.Cos(Degree2Rad(l))
            result(1) = Math.Sin(Degree2Rad(l)) * Math.Cos(axisTilt)
            result(2) = Math.Sin(Degree2Rad(l)) * Math.Sin(axisTilt)
            Return result
        End Function
        Private Function CalculateUniversalTime(dt As Date) As Double
            Return dt.Hour + dt.Minute / 60.0 + dt.Second / 3600.0
        End Function
        Private Function Degree2Rad(value As Double) As Double
            Return value * Math.PI / 180.0
        End Function
        Private Function Rad2Degree(value As Double) As Double
            Return value * 180.0 / Math.PI
        End Function
        Public Function CalculateSunPosition([date] As Date) As Double()
            Dim ut = CalculateUniversalTime([date])
            Dim mjt = CalcJulianDateTime([date], ut)

            Dim t0 = (CInt(mjt) - 51544.5) / 36525.0
            Dim eclipticalCoords = CalculateSunEclipticalCoordinates(ut, t0)
            Return CalculateCoordinates(mjt, t0, eclipticalCoords)
        End Function
        Public Function GetDayAndNightLineLatitudes(centerLat As Double, centerLon As Double, [step] As Double) As IList(Of Double)
            Dim result As IList(Of Double) = New List(Of Double)()
            Dim ct = -1.0 / Math.Tan(Degree2Rad(centerLat))
            Dim lon As Double = -180

            While lon <= 180
                Dim t = ct * Math.Cos(Degree2Rad(lon) - Degree2Rad(centerLon))
                Dim lat = Rad2Degree(Math.Atan(t))
                result.Add(lat)
                lon += [step]
            End While
            Return result
        End Function
        Public Function CalculateIsNorthNight(sunPosition As Double()) As Boolean
            Dim lat = Math.PI / 2.0
            Dim lon = -Math.PI
            Dim x = Math.Cos(lon) * Math.Cos(lat)
            Dim y = Math.Sin(lon) * Math.Cos(lat)
            Dim z = Math.Sin(lat)
            Return x * sunPosition(0) + y * sunPosition(1) + z * sunPosition(2) < 0
        End Function
    End Module
End Namespace
