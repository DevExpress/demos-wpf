Imports System
Imports System.Collections.Generic
Imports System.Windows.Data
Imports System.Windows.Markup
Imports System.Windows.Media

Namespace ControlsDemo.Helpers
    Public Class ColorPalette
        Private ReadOnly Shared Palette As List(Of Color)
        Shared Sub New()
            Palette = New List(Of Color)() From {
                ColorConverter.ConvertFromString("#4668a5"),
                ColorConverter.ConvertFromString("#a54671"),
                ColorConverter.ConvertFromString("#49a4be"),
                ColorConverter.ConvertFromString("#469ea5"),
                ColorConverter.ConvertFromString("#5848a5"),
                ColorConverter.ConvertFromString("#9462ae"),
                ColorConverter.ConvertFromString("#fcc653")
            }
        End Sub
        Public Shared Function GetColor(number As Integer) As Color
            If number >= Palette.Count Then
                Dim coef = number \ (Palette.Count - 1)
                number -= coef * (Palette.Count - 1)
            End If
            Return Palette(Math.Max(0, number))
        End Function
        Public Shared Function GetColor(number As Integer, opacity As Byte) As Color
            Dim res = GetColor(number)
            res.A = opacity
            Return res
        End Function
    End Class
    Public Class ColorPaletteConverter
        Implements IValueConverter
        Public Property Opacity As Byte
        Public Sub New()
            Opacity = 255
        End Sub
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.Convert
            If TypeOf value Is Integer Then Return ColorPalette.GetColor(CInt(value), Opacity)
            Return Colors.Transparent
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
    Public Class ColorPaletteConverterExtension
        Inherits MarkupExtension
        Public Property Opacity As Byte
        Public Sub New()
            Opacity = 255
        End Sub
        Public Overrides Function ProvideValue(serviceProvider As IServiceProvider) As Object
            Return New ColorPaletteConverter() With {
                .Opacity = Opacity
            }
        End Function
    End Class
End Namespace
