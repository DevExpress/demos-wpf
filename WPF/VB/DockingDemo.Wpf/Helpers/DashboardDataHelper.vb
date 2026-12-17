Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.Data
Imports System.Linq
Imports DevExpress.Data.Utils
Imports DevExpress.DemoData.Helpers

Namespace DockingDemo.Helpers
    Public Module DataLoader
        Private Function LoadData(fileName As String) As DataSet
            Dim path = DataFilesHelper.FindFile(String.Format("{0}.xml", fileName), DataFilesHelper.DataPath)
            Dim ds As DataSet = New DataSet()
            ds.ReadXml(path, XmlReadMode.ReadSchema)
            Return ds
        End Function
        Public Function LoadSales() As DataSet
            Return LoadData("DashboardSales")
        End Function
    End Module
    Public MustInherit Class SalesDataGenerator
        Public Class Context
            Private ReadOnly st As String
            Private ReadOnly prodName As String
            Private ReadOnly catName As String
            Private ReadOnly lPrice As Decimal
            Private ReadOnly uSoldGenerator As UnitsSoldRandomGenerator

            Public ReadOnly Property State As String
                Get
                    Return st
                End Get
            End Property
            Public ReadOnly Property ProductName As String
                Get
                    Return prodName
                End Get
            End Property
            Public ReadOnly Property CategoryName As String
                Get
                    Return catName
                End Get
            End Property
            Public ReadOnly Property ListPrice As Decimal
                Get
                    Return lPrice
                End Get
            End Property
            Public ReadOnly Property UnitsSoldGenerator As UnitsSoldRandomGenerator
                Get
                    Return uSoldGenerator
                End Get
            End Property

            Public Sub New(st As String, prodName As String, catName As String, lPrice As Decimal, uSoldGenerator As UnitsSoldRandomGenerator)
                Me.st = st
                Me.prodName = prodName
                Me.catName = catName
                Me.lPrice = lPrice
                Me.uSoldGenerator = uSoldGenerator
            End Sub
        End Class

        Protected Shared Function GetState(region As DataRow) As String
            Return region.Field(Of String)("Region")
        End Function
        Protected Shared Function GetProductName(product As DataRow) As String
            Return product.Field(Of String)("Name")
        End Function
        Protected Shared Function GetListPrice(product As DataRow) As Decimal
            Return product.Field(Of Decimal)("ListPrice")
        End Function

        Private ReadOnly ds As DataSet
        Private ReadOnly categoriesTable As DataTable
        Private ReadOnly productsTable As DataTable
        Private ReadOnly regionsTable As DataTable
        Private ReadOnly rand As NonCryptographicRandom = New NonCryptographicRandom(1)
        Private ReadOnly prodClassesField As ProductClasses
        Private ReadOnly regClassesField As RegionClasses

        Protected ReadOnly Property Regions As DataRowCollection
            Get
                Return regionsTable.Rows
            End Get
        End Property
        Protected ReadOnly Property Products As DataRowCollection
            Get
                Return productsTable.Rows
            End Get
        End Property
        Protected ReadOnly Property ProdClasses As ProductClasses
            Get
                Return prodClassesField
            End Get
        End Property
        Protected ReadOnly Property RegClasses As RegionClasses
            Get
                Return regClassesField
            End Get
        End Property
        Protected ReadOnly Property Random As NonCryptographicRandom
            Get
                Return rand
            End Get
        End Property

        Protected Sub New(ds As DataSet)
            Me.ds = ds
            categoriesTable = ds.Tables("Categories")
            productsTable = ds.Tables("Products")
            regionsTable = ds.Tables("Regions")
            prodClassesField = New ProductClasses(productsTable.Rows)
            regClassesField = New RegionClasses(regionsTable.Rows)
        End Sub
        Protected Function GetRegionWeigtht(region As DataRow) As Double
            Return regClassesField(region.Field(Of Integer)("RegionID"))
        End Function
        Protected Function GetProductClass(product As DataRow) As ProductClass
            Return prodClassesField(product.Field(Of Integer)("ProductID"))
        End Function
        Protected Function GetCategoryName(product As DataRow) As String
            Dim categoryId = product.Field(Of Integer)("CategoryID")
            Dim categoryRow As DataRow = categoriesTable.AsEnumerable().FirstOrDefault(Function(row) row.Field(Of Integer)("CategoryID") = categoryId)
            Return categoryRow.Field(Of String)("CategoryName")
        End Function
        Protected Function CreateUnitsSoldGenerator(regionWeight As Double, productClass As ProductClass) As UnitsSoldRandomGenerator
            Return New UnitsSoldRandomGenerator(rand, CInt(Math.Ceiling(productClass.SaleProbability * regionWeight)))
        End Function
        Protected MustOverride Sub Generate(context As Context)
        Protected Overridable Sub EndGenerate()
        End Sub
        Public Sub Generate()
            For Each region As DataRow In Regions
                Dim state = GetState(region)
                Dim regionWeight = GetRegionWeigtht(region)
                For Each product As DataRow In Products
                    Dim unitsSoldgenerator = CreateUnitsSoldGenerator(regionWeight, GetProductClass(product))
                    Generate(New Context(state, GetProductName(product), GetCategoryName(product), GetListPrice(product), unitsSoldgenerator))
                Next
            Next
            EndGenerate()
        End Sub
    End Class
    Public Class SalesPerformanceDataGenerator
        Inherits SalesDataGenerator
        Private ReadOnly monthlySalesField As List(Of MonthlySalesItem) = New List(Of MonthlySalesItem)()
        Private ReadOnly totalSalesField As List(Of TotalSalesItem) = New List(Of TotalSalesItem)()
        Private ReadOnly item As KeyMetricsItem = New KeyMetricsItem()

        Public ReadOnly Property MonthlySales As IEnumerable(Of MonthlySalesItem)
            Get
                Return monthlySalesField
            End Get
        End Property
        Public ReadOnly Property TotalSales As IEnumerable(Of TotalSalesItem)
            Get
                Return totalSalesField
            End Get
        End Property
        Public ReadOnly Property KeyMetrics As IEnumerable(Of KeyMetricsItem)
            Get
                Return New KeyMetricsItem() {item}
            End Get
        End Property

        Public Sub New(dataSet As DataSet)
            MyBase.New(dataSet)
        End Sub
        Protected Overrides Sub Generate(context As Context)
            Dim tsItem As TotalSalesItem = New TotalSalesItem With {
                .State = context.State,
                .Category = context.CategoryName,
                .Product = context.ProductName
            }
            Dim y = Date.Today.Year - 1
            For currentMonth = 1 To 12
                Dim dt As Date = New Date(y, currentMonth, 1)
                context.UnitsSoldGenerator.Next()
                Dim uSold = context.UnitsSoldGenerator.UnitsSold
                Dim uSoldTarget = context.UnitsSoldGenerator.UnitsSoldTarget
                Dim rev = uSold * context.ListPrice
                Dim revTarget = uSoldTarget * context.ListPrice
                monthlySalesField.Add(New MonthlySalesItem With {
                    .State = context.State,
                    .Product = context.ProductName,
                    .Category = context.CategoryName,
                    .CurrentDate = dt,
                    .UnitsSold = uSold,
                    .UnitsSoldTarget = uSoldTarget,
                    .Revenue = rev,
                    .RevenueTarget = revTarget
                })
                tsItem.RevenueYTD += rev
                tsItem.RevenueYTDTarget += revTarget
                tsItem.UnitsSoldYTD += uSold
                tsItem.UnitsSoldYTDTarget += uSoldTarget
                If currentMonth >= 10 AndAlso currentMonth <= 12 Then
                    tsItem.RevenueQTD += rev
                    tsItem.RevenueQTDTarget += revTarget
                End If
                item.RevenueYTD += rev
                item.RevenueYTDTarget += revTarget
            Next
            totalSalesField.Add(tsItem)
        End Sub
        Protected Overrides Sub EndGenerate()
            MyBase.EndGenerate()
            item.ExpencesYTD = item.RevenueYTDTarget * 0.2D
            item.ExpencesYTDTarget = item.RevenueYTDTarget * 0.1999D
            item.ProfitYTD = item.RevenueYTD - item.ExpencesYTD
            item.ProfitYTDTarget = item.RevenueYTDTarget - item.ExpencesYTDTarget
            item.AvgOrderSizeYTD = item.RevenueYTD * 0.006D
            item.AvgOrderSizeYTDTarget = item.RevenueYTDTarget * 0.0055D
            item.NewCustomersYTD = CInt(Math.Round(item.RevenueYTD * 0.0013D))
            item.NewCustomersYTDTarget = CInt(Math.Round(item.RevenueYTDTarget * 0.00125D))
            item.MarketShare = 0.23F
        End Sub
    End Class
    Public Class UnitsSoldRandomGenerator
        Const MinUnitsSold As Integer = 5

        Private ReadOnly rand As NonCryptographicRandom
        Private ReadOnly startUnitsSold As Integer
        Private prevUnitsSold As Integer?
        Private prevPrevUnitsSold As Integer?
        Private unitsSoldField As Integer
        Private unitsSoldTargetField As Integer
        Private isFirst As Boolean = True

        Public ReadOnly Property UnitsSold As Integer
            Get
                Return unitsSoldField
            End Get
        End Property
        Public ReadOnly Property UnitsSoldTarget As Integer
            Get
                Return unitsSoldTargetField
            End Get
        End Property

        Public Sub New(rand As NonCryptographicRandom, startUnitsSold As Integer)
            Me.rand = rand
            Me.startUnitsSold = Math.Max(startUnitsSold, MinUnitsSold)
        End Sub
        Public Sub [Next]()
            If isFirst Then
                unitsSoldField = startUnitsSold
                isFirst = False
            Else
                unitsSoldField = unitsSoldField + CInt(Math.Round(Random(rand, unitsSoldField * 0.5)))
                unitsSoldField = Math.Max(unitsSoldField, MinUnitsSold)
            End If
            Dim unitsSoldSum = unitsSoldField
            Dim count = 1
            If prevUnitsSold.HasValue Then
                unitsSoldSum += prevUnitsSold.Value
                count += 1
            End If
            If prevPrevUnitsSold.HasValue Then
                unitsSoldSum += prevPrevUnitsSold.Value
                count += 1
            End If
            unitsSoldTargetField = CInt(Math.Round(unitsSoldSum / count))
            unitsSoldTargetField = unitsSoldTargetField + CInt(Math.Round(Random(rand, unitsSoldTargetField)))
            prevPrevUnitsSold = prevUnitsSold
            prevUnitsSold = unitsSoldField
        End Sub
    End Class
    Public Class ProductClasses
        Inherits List(Of ProductClass)
        Default Public Overloads ReadOnly Property Item(productID As Integer) As ProductClass
            Get
                For Each productClass As ProductClass In Me
                    If productClass.ContainsProduct(productID) Then Return productClass
                Next
                Throw New ArgumentException("procutID")
            End Get
        End Property
        Public Sub New(products As ICollection)
            Add(New ProductClass(Nothing, 100D, 0.5))
            Add(New ProductClass(100D, 500D, 0.4))
            Add(New ProductClass(500D, 1500D, 0.3))
            Add(New ProductClass(1500D, Nothing, 0.2))
            For Each product As DataRow In products
                Dim productID = product.Field(Of Integer)("ProductID")
                Dim listPrice = product.Field(Of Decimal)("ListPrice")
                For Each productClass As ProductClass In Me
                    If productClass.AddProduct(productID, listPrice) Then Exit For
                Next
            Next
        End Sub
    End Class
    Public Class RegionClasses
        Inherits Dictionary(Of Integer, Double)
        Public Sub New(regions As ICollection)
            Dim numberEmployeesMin As Integer? = Nothing
            For Each region As DataRow In regions
                Dim numberEmployees = region.Field(Of Short)("NumberEmployees")
                numberEmployeesMin = If(numberEmployeesMin.HasValue, Math.Min(numberEmployeesMin.Value, numberEmployees), numberEmployees)
            Next
            For Each region As DataRow In regions
                Add(region.Field(Of Integer)("RegionID"), region.Field(Of Short)("NumberEmployees") / numberEmployeesMin.Value)
            Next
        End Sub
    End Class
    Public Class ProductClass
        Private ReadOnly productIDs As List(Of Integer) = New List(Of Integer)()
        Private ReadOnly minPrice As Decimal?
        Private ReadOnly maxPrice As Decimal?
        Private ReadOnly saleProbabilityField As Double

        Public ReadOnly Property SaleProbability As Double
            Get
                Return saleProbabilityField
            End Get
        End Property

        Public Sub New(minPrice As Decimal?, maxPrice As Decimal?, saleProbability As Double)
            Me.minPrice = minPrice
            Me.maxPrice = maxPrice
            saleProbabilityField = saleProbability
        End Sub
        Public Function AddProduct(productID As Integer, price As Decimal) As Boolean
            Dim satisfyMinPrice = Not minPrice.HasValue OrElse price >= minPrice.Value
            Dim satisfyMaxPrice = Not maxPrice.HasValue OrElse price < maxPrice.Value
            If satisfyMinPrice AndAlso satisfyMaxPrice Then
                productIDs.Add(productID)
                Return True
            End If
            Return False
        End Function
        Public Function ContainsProduct(productID As Integer) As Boolean
            Return productIDs.Contains(productID)
        End Function
    End Class
    Public Module DataHelper
        Public Function Random(pRandom As NonCryptographicRandom, deviation As Double, positive As Boolean) As Double
            Dim rand = pRandom.Next(If(positive, 0, -1000000), 1000000)
            Return rand / 1000000 * deviation
        End Function
        Public Function Random(pRandom As NonCryptographicRandom, deviation As Double) As Double
            Return Random(pRandom, deviation, False)
        End Function
    End Module
    Public Class TotalSalesItem
        Public Property State As String
        Public Property Category As String
        Public Property Product As String
        Public Property RevenueYTD As Decimal
        Public Property RevenueYTDTarget As Decimal
        Public Property RevenueQTD As Decimal
        Public Property RevenueQTDTarget As Decimal
        Public Property UnitsSoldYTD As Integer
        Public Property UnitsSoldYTDTarget As Integer
    End Class
    Public Class MonthlySalesItem
        Public Property State As String
        Public Property Product As String
        Public Property Category As String
        Public Property CurrentDate As Date
        Public Property Revenue As Decimal
        Public Property RevenueTarget As Decimal
        Public Property UnitsSold As Integer
        Public Property UnitsSoldTarget As Integer
    End Class
    Public Class KeyMetricsItem
        Public Property RevenueYTD As Decimal
        Public Property RevenueYTDTarget As Decimal
        Public Property ExpencesYTD As Decimal
        Public Property ExpencesYTDTarget As Decimal
        Public Property ProfitYTD As Decimal
        Public Property ProfitYTDTarget As Decimal
        Public Property AvgOrderSizeYTD As Decimal
        Public Property AvgOrderSizeYTDTarget As Decimal
        Public Property NewCustomersYTD As Integer
        Public Property NewCustomersYTDTarget As Integer
        Public Property MarketShare As Single
    End Class
End Namespace
