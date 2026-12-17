Imports System
Imports System.Globalization

Namespace ChartsDemo
    Friend Class MarkerSizeToLabelIndentConverter
        Inherits ForwardOnlyValueConverter
        Public Overrides Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object
            Return CDbl(value) / 2
        End Function
    End Class
End Namespace
