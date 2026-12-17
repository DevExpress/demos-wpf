Imports System
Imports System.Windows.Data

Namespace RichEditDemo
    Public Class PageInfoConverter
        Implements IMultiValueConverter
        Public Function Convert(values As Object(), targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IMultiValueConverter.Convert
            Return String.Format("PAGE: {0} OF {1}", values(0), values(1))
        End Function
        Public Function ConvertBack(value As Object, targetTypes As Type(), parameter As Object, culture As Globalization.CultureInfo) As Object() Implements IMultiValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
End Namespace
