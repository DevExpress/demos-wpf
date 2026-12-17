Imports System
Imports System.Globalization
Imports System.Windows.Data

Namespace CommonDemo.Helpers
    Public Class WindowShowTitleAndIconConverter
        Implements IMultiValueConverter
        Public Function Convert(values As Object(), targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IMultiValueConverter.Convert
            Return CBool(values(0))
        End Function
        Public Function ConvertBack(value As Object, targetTypes As Type(), parameter As Object, culture As CultureInfo) As Object() Implements IMultiValueConverter.ConvertBack
            Return New Object() {CBool(value), CBool(value)}
        End Function
    End Class



End Namespace
