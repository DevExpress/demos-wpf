Imports System
Imports System.Collections.Generic
Imports System.ComponentModel.DataAnnotations
Imports System.Data
Imports System.Linq
Imports System.Windows
Imports DevExpress.Data.Utils
Imports DevExpress.Utils

Namespace CommonChartsDemo

    Public Class BikeReportItem
        Inherits SalesProductData.SaleItemBase
    End Class
    Public Class BikeReportRangeItem
        Public Property Revenue As Decimal
        Public Property ReportDate As Date
    End Class

    Public Class BikeReport
        Public Property BicyclesData As List(Of BikeReportItem)
        Public Property BicycleRangesData As List(Of BikeReportRangeItem)
    End Class

    Public Class SalesProductData

        Friend Class ProductItemBase
            Public Property Product As String
            Public Property Category As String
            Public Property Price As Decimal
        End Class

        Public Class SaleItemBase
            Public Property Category As String
            Public Property UnitsSold As Integer
            Public Property Revenue As Decimal
            Public Property UnitsSoldTarget As Integer
            <DataType(DataType.Currency)>
            Public Property RevenueTarget As Decimal
            <DisplayFormat(DataFormatString:="p")>
            Public ReadOnly Property SalesDynamic As Single
                Get
                    Return (Revenue - RevenueTarget) / Revenue
                End Get
            End Property
            Public Property ReportDate As Date
        End Class

        Public Class SaleItem
            Inherits SaleItemBase
            Public Property State As String
            Public Property Product As String
            <DataType(DataType.Currency)>
            Public Property Price As Decimal
        End Class



        Private Shared rnd As NonCryptographicRandom = NonCryptographicRandom.Default
        Private Shared dataField As List(Of SaleItem)
        Private Shared bicyclesReportField As BikeReport

        Public Shared ReadOnly Property Data As List(Of SaleItem)
            Get
                Return If(dataField, Function()
                                         dataField = GetSalesData()
                                         Return dataField
                                     End Function())
            End Get
        End Property
        Public Shared ReadOnly Property BicyclesReport As BikeReport
            Get
                Return If(bicyclesReportField, Function()
                                                   bicyclesReportField = GenerateBicyclesReport()
                                                   Return bicyclesReportField
                                               End Function())
            End Get
        End Property

        Public Shared BikeCategories As List(Of String) = New List(Of String)() From {
            "Mountain",
            "Hybrid/Cross",
            "Road",
            "Comfort",
            "Youth",
            "Cruiser",
            "Electric"
        }

        Private Shared Function LoadData() As DataSet
            Dim ds As DataSet = New DataSet()
            Dim uri As Uri = New Uri(String.Format("/{0};component/Data/DashboardSales.xml", AssemblyHelper.GetPartialName(GetType(SalesProductData).Assembly)), UriKind.RelativeOrAbsolute)
            ds.ReadXml(Application.GetResourceStream(uri).Stream)
            Return ds
        End Function
        Private Shared Function CreateProductBase(dataRow As DataRow, categoryName As String) As Object
            Return New ProductItemBase() With {
                .Price = dataRow.Field(Of Decimal)("ListPrice"),
                .Product = dataRow.Field(Of String)("Name"),
                .Category = categoryName
            }
        End Function
        Private Shared Function GenerateData(regions As DataRowCollection, products As IEnumerable(Of ProductItemBase)) As List(Of SaleItem)
            Dim totalSales As List(Of SaleItem) = New List(Of SaleItem)()
            For Each region As DataRow In regions
                Dim state = CStr(region("Region"))
                Dim year = Date.Today.Year - 1
                For month As Integer = 1 To 12
                    For Each product In products
                        Dim tsItem As SaleItem = New SaleItem With {
                            .State = state,
                            .Category = product.Category,
                            .Product = product.Product,
                            .Price = product.Price
                        }
                        Dim dt As Date = New Date(year, month, 1)
                        Dim uSold = GetUnitsSold(product.Category)
                        Dim uSoldTarget As Integer = uSold + rnd.Next(-CInt(uSold * 0.2), CInt(uSold * 0.2))
                        Dim rev = uSold * product.Price
                        Dim revTarget = uSoldTarget * product.Price

                        tsItem.Revenue = rev
                        tsItem.RevenueTarget = revTarget
                        tsItem.UnitsSold = uSold
                        tsItem.UnitsSoldTarget = uSoldTarget
                        tsItem.ReportDate = dt

                        totalSales.Add(tsItem)
                    Next
                Next
            Next
            Return totalSales
        End Function
        Private Shared Function GetUnitsSold(category As String) As Integer
            Dim max = If(category.Equals("Bikes"), 50, 250)
            Return rnd.Next(1, max)
        End Function
        Private Shared Function GetState(region As DataRow) As String
            Return CStr(region("Region"))
        End Function
        Private Shared Function GetSalesData() As List(Of SaleItem)
            Dim dataSet As DataSet = LoadData()
            Dim products = dataSet.Tables("Products")
            Dim categories = dataSet.Tables("Categories")
            Dim regions = dataSet.Tables("Regions")

            Dim items = From t1 In products.AsEnumerable() Join t2 In categories.AsEnumerable() On t1("CategoryID") Equals t2("CategoryID") Select CreateProductBase(t1, CStr(t2("CategoryName")))

            Return GenerateData(regions.Rows, items.Cast(Of ProductItemBase)())
        End Function

        Private Shared Function GenerateBicyclesReport() As BikeReport
            Dim result As List(Of BikeReportItem) = New List(Of BikeReportItem)()
            Dim rangeData As List(Of BikeReportRangeItem) = New List(Of BikeReportRangeItem)()
            Dim year = Date.Today.Year - 1
            Dim startDate As Date = New Date(year, 1, 1)
            Dim averageMonthSold = 1700
            Dim averagePrice As Decimal = 900
            Dim [date] = startDate
            For day As Integer = 1 To 365 Step 7
                Dim revenue As Decimal = 0
                Dim minDay = rnd.Next(100, 200)
                Dim maxDay = rnd.Next(250, 300)
                [date] = startDate.AddDays(day)
                For i = 0 To BikeCategories.Count - 1
                    Dim category = BikeCategories(i)

                    Dim deltaCorrection As Double = 2 * rnd.NextDouble() + 0.2

                    Dim tsItem As BikeReportItem = New BikeReportItem With {
                        .Category = category
                    }
                    Dim correction As Double = 22 - i * 3 - rnd.NextDouble()
                    If day > minDay AndAlso day < maxDay Then correction += deltaCorrection
                    If day > maxDay Then correction -= deltaCorrection

                    Dim uSold As Integer = averageMonthSold * correction / 100.0
                    Dim uSoldTarget As Integer = uSold + rnd.Next(-CInt(uSold * 0.2), CInt(uSold * 0.2))
                    Dim rev = uSold * averagePrice
                    Dim revTarget = uSoldTarget * averagePrice

                    tsItem.Revenue = rev
                    tsItem.RevenueTarget = revTarget
                    tsItem.UnitsSold = uSold
                    tsItem.UnitsSoldTarget = uSoldTarget
                    tsItem.ReportDate = [date]
                    revenue += rev
                    result.Add(tsItem)
                Next

                rangeData.Add(New BikeReportRangeItem() With {
                    .ReportDate = [date],
                    .Revenue = revenue
                })
            Next
            Return New BikeReport() With {
                .BicyclesData = result,
                .BicycleRangesData = rangeData
            }
        End Function
    End Class
End Namespace
