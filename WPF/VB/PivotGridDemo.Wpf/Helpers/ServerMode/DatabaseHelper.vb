Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports DevExpress.Data.Utils

Namespace PivotGridDemo.Helpers
    Public Module DatabaseHelper
#Region "Fields"

        Private ReadOnly random As NonCryptographicRandom = NonCryptographicRandom.Default
        Private ReadOnly FirstNames As String() = {"Julia", "Stephanie", "Alex", "John", "Curtis", "Keith", "Timothy", "Jack", "Miranda", "Alice"}
        Private ReadOnly LastNames As String() = {"Black", "White", "Brown", "Smith", "Cooper", "Parker", "Walker", "Hunter", "Burton", "Douglas", "Fox", "Simpson"}
        Private ReadOnly Adjectives As String() = {"Ancient", "Modern", "Mysterious", "Elegant", "Red", "Green", "Blue", "Amazing", "Wonderful", "Astonishing", "Lovely", "Beautiful", "Inexpensive", "Famous", "Magnificent", "Fancy"}
        Private ReadOnly ProductNames As String() = {"Ice Cubes", "Bicycle", "Desk", "Hamburger", "Notebook", "Tea", "Cellphone", "Butter", "Frying Pan", "Napkin", "Armchair", "Chocolate", "Yoghurt", "Statuette", "Keychain"}
        Private ReadOnly CategoryNames As String() = {"Business", "Presents", "Accessories", "Home", "Hobby"}

        Private ReadOnly CustomersNames As String()
        Private ReadOnly SalesPersonsNames As String()
        Private ReadOnly Products As ProductDataRecord()

#End Region

        Sub New()
            CustomersNames = GenerateUniqueValues(random.Next(40, 50), AddressOf GeneratePersonName).ToArray()
            SalesPersonsNames = GenerateUniqueValues(random.Next(40, 50), AddressOf GeneratePersonName).ToArray()
            Products = GenerateProducts()
        End Sub

#Region "Public"

        Public Function CreateValues() As Dictionary(Of String, Object)
            Dim dict = New Dictionary(Of String, Object)()
            Dim product = GetProduct()
            dict.Add("OrderDate", GetOrderDate())
            dict.Add("Quantity", GetQuantity())
            dict.Add("UnitPrice", GetProductPrice(product))
            dict.Add("CustomerName", GetCustomerName())
            dict.Add("ProductName", product.ProductName)
            dict.Add("CategoryName", product.CategoryName)
            dict.Add("SalesPersonName", GetSalesPersonName())
            Return dict
        End Function

        Public Function GetOrderDate() As Date
            Return New Date(random.Next(2007, 2015), random.Next(1, 13), random.Next(1, 28))
        End Function
        Public Function GetQuantity() As Integer
            Return random.Next(1, 100)
        End Function
        Public Function GetProductPrice(product As ProductDataRecord) As Decimal
            Dim price = product.UnitPrice * CDec((0.5 + random.NextDouble()))
            Return Math.Round(price, 2)
        End Function
        Public Function GetProduct() As ProductDataRecord
            Return Products(random.Next(Products.Length))
        End Function
        Public Function GetCustomerName() As String
            Return CustomersNames(random.Next(CustomersNames.Length))
        End Function
        Public Function GetSalesPersonName() As String
            Return SalesPersonsNames(random.Next(SalesPersonsNames.Length))
        End Function

#End Region
#Region "Private"

        Private Function GenerateUniqueValues(Of T)(count As Integer, generateValue As Func(Of T)) As List(Of T)
            Dim values = New HashSet(Of T)()
            While values.Count < count
                Dim value = generateValue()
                values.Add(value)
            End While
            Return values.ToList()
        End Function

        Private Function GenerateProducts() As ProductDataRecord()
            Return GenerateUniqueValues(random.Next(80, 100), New Func(Of String)(AddressOf GenerateProductName)).[Select](Function(productName) New ProductDataRecord With {
    .ProductName = productName,
    .UnitPrice = random.Next(10, 500),
    .CategoryName = GenerateCategoryName()
                }).ToArray()
        End Function
        Private Function GenerateCategoryName() As String
            Return CategoryNames(random.Next(CategoryNames.Length))
        End Function
        Private Function GeneratePersonName() As String
            Return FirstNames(random.Next(FirstNames.Length)) & " " & LastNames(random.Next(LastNames.Length))
        End Function
        Private Function GenerateProductName() As String
            Return Adjectives(random.Next(Adjectives.Length)) & " " & ProductNames(random.Next(ProductNames.Length))
        End Function
#End Region
    End Module
End Namespace
