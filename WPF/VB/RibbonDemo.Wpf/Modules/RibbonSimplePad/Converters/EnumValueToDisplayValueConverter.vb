Imports System
Imports System.Collections.Generic
Imports System.ComponentModel.DataAnnotations
Imports System.Linq
Imports System.Windows
Imports System.Windows.Data

Namespace RibbonDemo
    Public Class EnumValueToDisplayValueConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.Convert
            If value Is Nothing Then Return DependencyProperty.UnsetValue
            Dim customAttributes As IEnumerable(Of Attribute) = value.GetType().GetField(value.ToString()).GetCustomAttributes(False).Cast(Of Attribute)()
            Dim displayAttribute As DisplayAttribute = customAttributes.OfType(Of DisplayAttribute)().FirstOrDefault()
            Return If(displayAttribute Is Nothing, [Enum].GetName(value.GetType(), value), displayAttribute.Name)
        End Function

        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
End Namespace
