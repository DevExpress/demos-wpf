Imports System
Imports System.Globalization
Imports System.Windows.Data
Imports DevExpress.Mvvm
Imports DevExpress.Xpf.Charts

Namespace CommonChartsDemo
    Public Class AggregateTypeToAggregateFunctionConverter
        Implements IValueConverter
#Region "IValueConverter Members"
        Private Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Dim aType As EnumMemberInfo = TryCast(value, EnumMemberInfo)
            If aType Is Nothing Then Return AggregateFunction.None
            Return CType(System.Convert.ToInt32(aType.Id), AggregateFunction)
        End Function
        Private Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Return Nothing
        End Function
#End Region
    End Class
End Namespace
