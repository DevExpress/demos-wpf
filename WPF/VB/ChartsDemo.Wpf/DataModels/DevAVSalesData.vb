Imports System
Imports System.Collections.Generic
Imports System.Data
Imports System.Globalization
Imports DevExpress.Data.Utils

Namespace ChartsDemo

    Public Class DevAVSaleItem
        Private ReadOnly saleItemsField As List(Of DevAVSaleItem) = New List(Of DevAVSaleItem)()

        Public Property OrderDate As Date
        Public Property Product As String
        Public Property Company As String
        Public Property Month As String
        Public Property Income As Double
        Public Property Revenue As Double
        Public Property Category As String
        Public ReadOnly Property SaleItems As List(Of DevAVSaleItem)
            Get
                Return saleItemsField
            End Get
        End Property
        Public ReadOnly Property TotalIncome As Double
            Get
                Dim total As Double = 0
                For Each saleItem In SaleItems
                    total += saleItem.Income
                Next
                Return total
            End Get
        End Property

    End Class


    Public Class DevAVSales
        Private ReadOnly companies As String() = New String() {"DevAV North", "DevAV South", "DevAV West", "DevAV East", "DevAV Central"}
        Private categorizedProductsField As Dictionary(Of String, List(Of String))
        Private ReadOnly rnd As NonCryptographicRandom = New NonCryptographicRandom(2019)
        Private endDate As Date

        Private ReadOnly Property CategorizedProducts As Dictionary(Of String, List(Of String))
            Get
                If categorizedProductsField Is Nothing Then
                    categorizedProductsField = New Dictionary(Of String, List(Of String))()
                    categorizedProductsField("Cell Phones") = New List(Of String)() From {
                        "Smartphones",
                        "Mobile Phones",
                        "Smart Watches",
                        "Sim Cards"
                    }
                    categorizedProductsField("Computers") = New List(Of String)() From {
                        "PCs",
                        "Laptops",
                        "Tablets",
                        "Printers"
                    }
                    categorizedProductsField("TV, Audio") = New List(Of String)() From {
                        "TVs",
                        "Home Audio",
                        "Headphones",
                        "DVD Players"
                    }
                    categorizedProductsField("Car Electronics") = New List(Of String)() From {
                        "GPS Units",
                        "Radars",
                        "Car Alarms",
                        "Car Accessories"
                    }
                    categorizedProductsField("Power Devices") = New List(Of String)() From {
                        "Batteries",
                        "Chargers",
                        "Converters",
                        "Testers",
                        "AC/DC Adapters"
                    }
                    categorizedProductsField("Photo") = New List(Of String)() From {
                        "Cameras",
                        "Camcorders",
                        "Binoculars",
                        "Flashes",
                        "Tripodes"
                    }
                End If
                Return categorizedProductsField
            End Get
        End Property

        Public Sub New()
            Dim now = Date.Now
            endDate = New Date(now.Year, now.Month, 1)
        End Sub

        Public Function GetProductsByMonths() As List(Of DevAVSaleItem)
            Dim rnd As NonCryptographicRandom = New NonCryptographicRandom(1)
            Dim items As List(Of DevAVSaleItem) = New List(Of DevAVSaleItem)()
            For Each company In companies
                For Each product In CategorizedProducts("Photo")
                    Dim dateTime As Date = New Date(Date.Now.Year, 12, 01)
                    For i = 0 To 11
                        Dim income = rnd.Next(20, 100)
                        Dim revenue = income + rnd.Next(20, 50)
                        items.Add(New DevAVSaleItem() With {
                            .Company = company,
                            .Product = product,
                            .Month = dateTime.AddMonths(1).ToString("MMMM", CultureInfo.InvariantCulture),
                            .Income = income,
                            .Revenue = revenue
                        })
                        dateTime = dateTime.AddMonths(1)
                    Next
                Next
            Next
            Return items
        End Function
        Public Function GetProductsByCompany(companyIndex As Integer) As List(Of DevAVSaleItem)
            Dim rnd As NonCryptographicRandom = New NonCryptographicRandom(companyIndex)
            Dim items As List(Of DevAVSaleItem) = New List(Of DevAVSaleItem)()
            For Each category In CategorizedProducts.Keys
                For Each product In CategorizedProducts(category)
                    Dim income = rnd.Next(20, 100)
                    Dim revenue = income + rnd.Next(20, 50)
                    items.Add(New DevAVSaleItem() With {
                        .Company = companies(companyIndex),
                        .Product = product,
                        .Income = income,
                        .Revenue = revenue,
                        .Category = category
                    })
                Next
            Next
            Return items
        End Function
        Public Function GetSalesMixByRegion() As DataTable
            Dim table As DataTable = New DataTable()
            table.Columns.AddRange(New DataColumn() {New DataColumn("ProductCategory", GetType(String)), New DataColumn("Region", GetType(String)), New DataColumn("Sales", GetType(Decimal))})

            table.Rows.Add("Video players", "Asia", 853R)
            table.Rows.Add("Video players", "Australia", 321R)
            table.Rows.Add("Video players", "Europe", 655R)
            table.Rows.Add("Video players", "North America", 1325R)
            table.Rows.Add("Video players", "South America", 653R)

            table.Rows.Add("Automation", "Asia", 172R)
            table.Rows.Add("Automation", "Australia", 255R)
            table.Rows.Add("Automation", "Europe", 981R)
            table.Rows.Add("Automation", "North America", 963R)
            table.Rows.Add("Automation", "South America", 123R)

            table.Rows.Add("Monitors", "Asia", 1011R)
            table.Rows.Add("Monitors", "Australia", 359R)
            table.Rows.Add("Monitors", "Europe", 721R)
            table.Rows.Add("Monitors", "North America", 565R)
            table.Rows.Add("Monitors", "South America", 532R)

            table.Rows.Add("Projectors", "Asia", 998R)
            table.Rows.Add("Projectors", "Australia", 222R)
            table.Rows.Add("Projectors", "Europe", 865R)
            table.Rows.Add("Projectors", "North America", 787R)
            table.Rows.Add("Projectors", "South America", 332R)

            table.Rows.Add("Televisions", "Asia", 1356R)
            table.Rows.Add("Televisions", "Australia", 232R)
            table.Rows.Add("Televisions", "Europe", 1323R)
            table.Rows.Add("Televisions", "North America", 1125R)
            table.Rows.Add("Televisions", "South America", 865R)

            Return table
        End Function
        Public Function GetProductsIncome() As List(Of DevAVSaleItem)
            Dim rnd As NonCryptographicRandom = New NonCryptographicRandom(1)
            Dim items As List(Of DevAVSaleItem) = New List(Of DevAVSaleItem)()
            For i = 0 To 49
                For Each product In CategorizedProducts("Photo")
                    items.Add(New DevAVSaleItem() With {
                        .Product = product,
                        .Income = rnd.Next(20, 100)
                    })
                Next
            Next
            Return items
        End Function
        Public Function GetCategoriesIncome() As List(Of DevAVSaleItem)
            Dim rnd As NonCryptographicRandom = New NonCryptographicRandom(4)
            Dim categoryItems As List(Of DevAVSaleItem) = New List(Of DevAVSaleItem)()
            For Each category In CategorizedProducts.Keys
                Dim categoryItem As DevAVSaleItem = New DevAVSaleItem() With {
                    .Category = category
                }
                For Each product In CategorizedProducts(category)
                    Dim year = Date.Now.Year - 1
                    Dim dateTime As Date = New Date(year, 1, 1)
                    For i = 0 To 11
                        categoryItem.SaleItems.Add(New DevAVSaleItem() With {
                            .Category = category,
                            .Product = product,
                            .OrderDate = dateTime.AddMonths(i),
                            .Income = Math.Round(rnd.NextDouble() * 50 + 20, 2)
                        })
                    Next
                Next
                categoryItems.Add(categoryItem)
            Next
            Return categoryItems
        End Function
        Private Function GenerateSalesForProduct(companyFactor As Double, categoryFactor As Double) As List(Of DevAVMonthlyIncome)
            Dim data As List(Of DevAVMonthlyIncome) = New List(Of DevAVMonthlyIncome)()
            Dim year = Date.Now.Year - 1
            Dim baseDate As Date = New Date(year, 1, 1)
            Dim maxIncome = rnd.Next(60, 140)
            For i = 0 To 999
                If i Mod 100 = 0 Then maxIncome = Math.Max(40, rnd.Next(maxIncome - 20, maxIncome + 20))
                Dim month = endDate.AddDays(-i - 1)
                Dim income = rnd.Next(20, maxIncome) * companyFactor * categoryFactor
                Dim monthlyIncome As DevAVMonthlyIncome = New DevAVMonthlyIncome(month, income)
                data.Add(monthlyIncome)
            Next
            Return data
        End Function
        Private Function GenerateCategoryProducts(categoryProductsPair As KeyValuePair(Of String, List(Of String)), companyFactor As Double, categoryFactor As Double) As List(Of DevAVProduct)
            Dim products As List(Of DevAVProduct) = New List(Of DevAVProduct)()
            For Each productName In categoryProductsPair.Value
                Dim sales = GenerateSalesForProduct(companyFactor, categoryFactor)
                Dim product As DevAVProduct = New DevAVProduct(productName, sales)
                products.Add(product)
            Next
            Return products
        End Function
        Private Function GenerateBranchSales(companyFactor As Double) As List(Of DevAVProductCategory)
            Dim categories As List(Of DevAVProductCategory) = New List(Of DevAVProductCategory)()
            For Each categoryProductsPair In CategorizedProducts
                Dim categoryFactor As Double = rnd.NextDouble() * 0.6 + 1
                Dim products = GenerateCategoryProducts(categoryProductsPair, companyFactor, categoryFactor)
                Dim category As DevAVProductCategory = New DevAVProductCategory(categoryProductsPair.Key, products)
                categories.Add(category)
            Next
            Return categories
        End Function
        Friend Function GetHierarchicalSalesData() As List(Of DevAVBranch)
            Dim data As List(Of DevAVBranch) = New List(Of DevAVBranch)()
            For Each branchName In companies
                Dim companyFactor As Double = rnd.NextDouble() * 0.6 + 1
                Dim categories = GenerateBranchSales(companyFactor)
                Dim branch As DevAVBranch = New DevAVBranch(branchName, categories)
                data.Add(branch)
            Next
            Return data
        End Function
    End Class
End Namespace
