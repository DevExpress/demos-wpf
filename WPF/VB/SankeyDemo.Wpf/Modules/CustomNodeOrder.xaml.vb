Imports System
Imports System.Globalization
Imports System.Windows.Data
Imports DevExpress.Xpf.Charts.Sankey

Namespace SankeyDemo
    Public Partial Class CustomNodeOrder
        Inherits SankeyDemoModule
        Public Sub New()
            InitializeComponent()
        End Sub
    End Class

    Public Class CustomNodeOrderDemoToolTipHeaderConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            If TypeOf value Is SankeyNode Then
                Dim node = CType(value, SankeyNode)
                Dim prefix = ""
                Select Case node.Level
                    Case 0
                        prefix = "Company"
                    Case 1
                        prefix = "Product Category"
                    Case 2
                        prefix = "Ship mode"
                    Case 3
                        prefix = "Customer Country"
                End Select
                Return prefix & ": " & node.Tag.ToString()
            ElseIf TypeOf value Is SankeyLink Then
                Return CType(value, SankeyLink).SourceNode.Tag.ToString() & " → " & CType(value, SankeyLink).TargetNode.Tag.ToString()
            End If
            Return String.Empty
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
    Public Class CustomNodeOrderDemoToolTipContentConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Dim text = ""
            Dim format = CultureInfo.InvariantCulture.NumberFormat
            If TypeOf value Is SankeyNode Then
                Dim node = CType(value, SankeyNode)
                text = "$" & node.TotalWeight.ToString("#,0.00", format)
            ElseIf TypeOf value Is SankeyLink Then
                Dim link = CType(value, SankeyLink)
                text = "$" & link.TotalWeight.ToString("#,0.00", format)
            End If
            Return text
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class

    Public Class NodeComparerConverter
        Implements IMultiValueConverter
        Public Function Convert(values As Object(), targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IMultiValueConverter.Convert
            Dim comparerName As String = values(0).ToString()
            Dim comparer As AscendingOrDescendingNodeComparer
            If Equals(comparerName, "Total Weight") Then
                comparer = New TotalWeightComparer()
            ElseIf Equals(comparerName, "Output Link Count") Then
                comparer = New OutputLinkCountComparer()
            Else
                comparer = New NodeNameComparer()
            End If
            comparer.Ascending = False
            If Equals(values(1).ToString(), "Ascending") Then comparer.Ascending = True

            Return comparer
        End Function

        Public Function ConvertBack(value As Object, targetTypes As Type(), parameter As Object, culture As CultureInfo) As Object() Implements IMultiValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
End Namespace
