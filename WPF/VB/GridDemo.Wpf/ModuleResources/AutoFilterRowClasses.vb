Imports System
Imports System.Windows
Imports System.Windows.Data

Namespace GridDemo
    Public Class AutoFilterConditionVisibilityConverter
        Implements IValueConverter
        Private Function Convert(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.Convert
            Dim strValue = CStr(value)
            Return If(Equals(strValue, "ToId") OrElse Equals(strValue, "HasAttachment") OrElse Equals(strValue, "Sent"), Visibility.Collapsed, Visibility.Visible)
        End Function
        Private Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
End Namespace
