Imports System.Collections.Generic
Imports System.Linq
Imports DevExpress.Data.Utils
Imports DevExpress.DemoData.Models

Namespace GridDemo
    Public Module GroupIntervalData
        Public rnd As NonCryptographicRandom = NonCryptographicRandom.Default
        Public ReadOnly Property Invoices As List(Of Invoice)
            Get
                Dim lInvoices = NWindContext.Create().Invoices.ToList()
                For Each invoice In lInvoices
                    invoice.OrderDate = GetDate(True)
                Next
                Return lInvoices
            End Get
        End Property
        Public ReadOnly Property Products As List(Of ProductInfo)
            Get
                Const rowCount = 1000
                Dim lProducts = NWindContext.Create().Products.ToList()
                Dim shuffledProducts = New List(Of ProductInfo)()
                For i = 0 To rowCount - 1
                    Dim product = lProducts(rnd.Next(lProducts.Count - 1))
                    shuffledProducts.Add(New ProductInfo() With {
                        .ProductName = product.ProductName,
                        .UnitPrice = product.UnitPrice,
                        .Count = GetCount(),
                        .OrderDate = GetDate(False)
                    })
                Next
                Return shuffledProducts
            End Get
        End Property
        Private Function GetDate(range As Boolean) As Date
            Dim result = Date.Now
            Dim r = rnd.Next(20)
            If range Then
                If r > 1 Then result = result.AddDays(rnd.Next(80) - 40)
                If r > 18 Then result = result.AddMonths(rnd.Next(18))
            Else
                result = result.AddDays(rnd.Next(r * 30) - r * 15)
            End If
            Return result
        End Function
        Private Function GetCount() As Decimal
            Return rnd.Next(50) + 10
        End Function
    End Module
    Public Class ProductInfo
        Public Property ProductName As String
        Public Property UnitPrice As Decimal?
        Public Property Count As Decimal
        Public Property OrderDate As Date
    End Class
End Namespace
