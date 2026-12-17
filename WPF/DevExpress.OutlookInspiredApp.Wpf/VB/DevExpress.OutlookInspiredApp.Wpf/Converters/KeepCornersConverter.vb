Imports System
Imports System.Windows
Imports System.Windows.Data
Imports System.Windows.Markup

Namespace DevExpress.DevAV

    Public Class KeepCornersConverter
        Inherits MarkupExtension
        Implements IValueConverter

        Public Overrides Function ProvideValue(ByVal serviceProvider As IServiceProvider) As Object
            Return Me
        End Function

        Public Function Convert(ByVal value As Object, ByVal targetType As Type, ByVal parameter As Object, ByVal culture As Globalization.CultureInfo) As Object Implements IValueConverter.Convert
            If Not(TypeOf value Is CornerRadius) Then Return Nothing
            Dim source As CornerRadius = CType(value, CornerRadius)
            Dim result As CornerRadius = New CornerRadius(0)
            For Each corner As String In(If(TryCast(parameter, String), String.Empty)).Split({","c, " "c}, StringSplitOptions.RemoveEmptyEntries)
                Select Case corner
                    Case "TopLeft"
                        result.TopLeft = source.TopLeft
                    Case "TopRight"
                        result.TopRight = source.TopRight
                    Case "BottomRight"
                        result.BottomRight = source.BottomRight
                    Case "BottomLeft"
                        result.BottomLeft = source.BottomLeft
                End Select
            Next

            Return result
        End Function

        Public Function ConvertBack(ByVal value As Object, ByVal targetType As Type, ByVal parameter As Object, ByVal culture As Globalization.CultureInfo) As Object Implements IValueConverter.ConvertBack
            Return Binding.DoNothing
        End Function
    End Class
End Namespace
