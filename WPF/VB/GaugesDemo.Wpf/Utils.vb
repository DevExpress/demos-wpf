Imports System
Imports System.Windows.Data
Imports System.Windows.Markup
Imports DevExpress.Utils

Namespace GaugesDemo
    Public Class BoolToDefaultBooleanConverter
        Inherits MarkupExtension
        Implements IValueConverter
        Public Overrides Function ProvideValue(serviceProvider As IServiceProvider) As Object
            Return Me
        End Function

#Region "IValueConvector implementation"
        Private Function Convert(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.Convert
            Return If(value, DefaultBoolean.True, DefaultBoolean.False)
        End Function
        Private Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
#End Region
    End Class
End Namespace
