Imports System
Imports System.Globalization
Imports System.Windows.Data
Imports System.Windows.Markup

#If DEBUG
Namespace ChartsDemo

    Friend Class DebugConverter
        Inherits MarkupExtension
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Return value
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Return value
        End Function
        Public Overrides Function ProvideValue(serviceProvider As IServiceProvider) As Object
            Return Me
        End Function
    End Class

End Namespace
#End If
