Imports System
Imports System.Collections.Generic
Imports System.ComponentModel.DataAnnotations
Imports System.Linq
Imports System.Reflection
Imports System.Windows
Imports DevExpress.Data.Utils
Imports DevExpress.DemoData.Models
Imports DevExpress.Utils
Imports System.Runtime.InteropServices

Namespace TreeListDemo
    Public Class DataGenerator
        Private Shared AddrAdnCity As Tuple(Of String, String)()
        Private Shared Groups As String() = New String() {"Administration", "Inventory", "Manufacturing", "Quality", "Research", "Sales"}
        Private Shared Titles As String()
        Private Shared Employers As String()
        Private Shared ProductData As ProductData()
        Private Shared Salary As Decimal() = New Decimal() {5000D, 5500D, 6000D, 6500D, 7000D}
        Private Shared FirstNames_Male As String() = New String() {"Bob", "Michael", "Mike", "Bryan", "Steve", "Alex", "Don", "David", "Jim", "Jo"}
        Private Shared FirstNames_Female As String() = New String() {"Anne", "Sandra", "Samantha"}
        Private Shared FirstNames As String()
        Private Shared LastNames As String() = New String() {"Dodsworth", "Smith", "Miller", "Vargas", "Mares", "Ralls", "Seamans", "Myer", "Moreland", "Walton", "Masters", "Berry", "Hines"}
        Private Shared Passwords As String() = New String() {"password1", "password2", "password3"}
        Private Shared Chars As Char() = New Char() {"a"c, "b"c, "c"c, "d"c, "A"c, "B"c, "C"c, "D"c}
        Private Shared Strings As String() = New String() {"string1", "string2", "string3", "string4"}

        Private Shared rnd As NonCryptographicRandom = NonCryptographicRandom.System

        Shared Sub New()
            Dim allFirstNames As List(Of String) = New List(Of String)(FirstNames_Male)
            allFirstNames.AddRange(FirstNames_Female)
            FirstNames = allFirstNames.ToArray()
            Dim categoryDataList As List(Of CategoryData) = ExtractCategoryDataList()
            ProductData = ExtractProductDataList(categoryDataList).ToArray()
            Titles = ExtractTitles().ToArray()
            Employers = ExtractEmployers().ToArray()
            AddrAdnCity = ExtractAddressAndCity().ToArray()
        End Sub

        Public Shared Function GetFirstName(Optional gndr As Gender? = Nothing) As String
            If Not gndr.HasValue Then Return FirstNames(rnd.Next(0, FirstNames.Length))
            Dim value = gndr.Value
            Select Case value
                Case Gender.Male
                    Return FirstNames_Male(rnd.Next(0, FirstNames_Male.Length))
                Case Else
                    Return FirstNames_Female(rnd.Next(0, FirstNames_Female.Length))
            End Select
        End Function
        Public Shared Function GetProductData() As ProductData
            Return ProductData(rnd.Next(0, ProductData.Length))
        End Function
        Public Shared Function GetLastName() As String
            Return LastNames(rnd.Next(0, LastNames.Length))
        End Function
        Public Shared Function GetGroup() As String
            Return Groups(rnd.Next(0, Groups.Length))
        End Function
        Public Shared Function GetTitle() As String
            Return Titles(rnd.Next(0, Titles.Length))
        End Function
        Public Shared Function GetEmployer() As String
            Return Employers(rnd.Next(0, Employers.Length))
        End Function
        Public Shared Function GetPhone() As String
            Dim phone = String.Empty
            While phone.Length <= 10
                phone += rnd.Next(10).ToString()
            End While
            Return phone
        End Function
        Public Shared Function GetEmail() As String
            Return GetString() & "@example.com"
        End Function
        Public Shared Function GetAddressAndCity() As Tuple(Of String, String)
            Return AddrAdnCity(rnd.Next(0, AddrAdnCity.Length))
        End Function
        Public Shared Function GetNullableInt() As Integer?
            If GetIsNull() Then Return Nothing
            Return GetInt()
        End Function
        Public Shared Function GetInt() As Integer
            Return rnd.Next(1, 100)
        End Function
        Private Shared id As Integer = 0
        Private Shared Function GetTreeID() As Integer
            Dim currentId = id + 1 'VB
            id += 1
            Return currentId
        End Function
        Public Shared Function GetID() As Tuple(Of Integer, Integer)
            Dim id As Integer = GetTreeID()
            Dim parentID = id Mod 4
            Return New Tuple(Of Integer, Integer)(id, parentID)
        End Function

        Public Shared Function GetNullableDecimal() As Decimal?
            If GetIsNull() Then Return Nothing
            Return GetDecimal()
        End Function
        Public Shared Function GetSalary() As Decimal
            Return Salary(rnd.Next(0, Salary.Length))
        End Function
        Public Shared Function GetDecimal() As Decimal
            Return New Decimal(GetDouble())
        End Function
        Public Shared Function GetNullableDouble() As Double?
            If GetIsNull() Then Return Nothing
            Return GetDouble()
        End Function
        Public Shared Function GetDouble() As Double
            Return Math.Round(rnd.NextDouble() * 100, 2)
        End Function
        Private Shared Function GetIsNull() As Boolean
            Return rnd.Next(0, 10) < 3
        End Function
        Private Shared Function GetSSN() As String
            Dim ssn = String.Empty
            While ssn.Length <= 11
                If ssn.Length = 3 OrElse ssn.Length = 6 Then
                    ssn += "-"
                Else
                    ssn += rnd.Next(10).ToString()
                End If
            End While
            Return ssn
        End Function
        Public Shared Function GetPoint() As Point
            Return New Point(Math.Round(rnd.NextDouble() * 10, 2), Math.Round(rnd.NextDouble() * 10, 2))
        End Function
        Public Shared Function GetMultiLineString() As String
            Return "Line 1." & Microsoft.VisualBasic.vbLf & "Line 2."
        End Function
        Public Shared Function GetAge() As Integer
            Return rnd.Next(30, 50)
        End Function
        Public Shared Function GetString() As String
            Return Strings(rnd.Next(0, Strings.Length))
        End Function
        Public Shared Function GetPassword() As String
            Return Passwords(rnd.Next(0, Passwords.Length))
        End Function
        Public Shared Function GetNullableBool() As Boolean?
            If GetIsNull() Then Return Nothing
            Return GetBool()
        End Function
        Public Shared Function GetBool() As Boolean
            Return rnd.Next(2) = 1
        End Function
        Public Shared Function GetNullableChar() As Char?
            If GetIsNull() Then Return Nothing
            Return GetChar()
        End Function
        Public Shared Function GetChar() As Char
            Return Chars(rnd.Next(0, Chars.Length))
        End Function
        Public Shared Function GetNullableEnumValue(enumType As Type) As Object
            If GetIsNull() Then Return Nothing
            Return GetEnumValue(enumType)
        End Function
        Public Shared Function GetEnumValue(enumType As Type) As Object
            Dim values = enumType.GetValues
            Return values.GetValue(rnd.Next(0, values.Length))
        End Function
        Public Shared Function GetGender() As Gender
            Return GetEnumValue(GetType(Gender))
        End Function
        Public Shared Function GetNullableDateTime() As Date?
            If GetIsNull() Then Return Nothing
            Return GetDateTime()
        End Function
        Public Shared Function GetDateTime() As Date
            Return Date.Now - TimeSpan.FromDays(rnd.Next(60))
        End Function
        Public Shared Function GetHireDate() As Date
            Return Date.Now - TimeSpan.FromDays(rnd.Next(60, 365 * 5))
        End Function
        Public Shared Function GetBirthDate() As Date
            Return Date.Now - TimeSpan.FromDays(GetAge() * rnd.Next(300, 400))
        End Function
        Public Shared Function GetObjects(objectType As Type, count As Integer) As List(Of Object)
            id = 0
            Dim result As List(Of Object) = New List(Of Object)()
            While result.Count <= count
                result.Add(GetNewObject(objectType))
            End While
            Return result
        End Function

        Public Shared Function GetNewObject(objectType As Type) As Object
            Dim newObject = Activator.CreateInstance(objectType)
            Dim typeInfo = objectType.GetProperties(BindingFlags.Instance Or BindingFlags.Public)
            Dim productData As ProductData = GetProductData()
            Dim currentGender As Gender = GetGender()
            Dim addrAdnCity As Tuple(Of String, String) = GetAddressAndCity()
            Dim id As Tuple(Of Integer, Integer) = GetID()
            For Each info In typeInfo
                If Not info.CanWrite Then Continue For
                If info.PropertyType Is GetType(Gender) Then
                    info.SetValue(newObject, currentGender, Nothing)
                    Continue For
                End If
                Dim dType = GetDataTypeAttribute(info)
                If dType IsNot Nothing Then
                    Select Case dType.DataType
                        Case DataType.MultilineText
                            info.SetValue(newObject, GetMultiLineString(), Nothing)
                            Continue For
                        Case DataType.Password
                            info.SetValue(newObject, GetPassword(), Nothing)
                            Continue For
                        Case DataType.PhoneNumber
                            info.SetValue(newObject, GetPhone(), Nothing)
                            Continue For
                        Case DataType.Currency
                            If Equals(info.Name, "Salary") Then
                                info.SetValue(newObject, GetSalary(), Nothing)
                                Continue For
                            End If
                            info.SetValue(newObject, GetDecimal(), Nothing)
                            Continue For
                    End Select
                End If
                If info.PropertyType.IsEnum Then
                    info.SetValue(newObject, GetEnumValue(info.PropertyType), Nothing)
                    Continue For
                End If
                If IsNullableType(info.PropertyType) AndAlso GetNullableType(info.PropertyType).IsEnum Then
                    info.SetValue(newObject, GetNullableEnumValue(GetNullableType(info.PropertyType)), Nothing)
                    Continue For
                End If
                Dim nullable = False
                If IsPropertyOfType(info, GetType(Integer), nullable) Then
                    If Equals(info.Name, "Age") Then
                        info.SetValue(newObject, GetAge(), Nothing)
                        Continue For
                    End If
                    If Equals(info.Name, "ID") Then
                        info.SetValue(newObject, id.Item1, Nothing)
                        Continue For
                    End If
                    If Equals(info.Name, "ParentID") Then
                        info.SetValue(newObject, id.Item2, Nothing)
                        Continue For
                    End If
                    info.SetValue(newObject, If(nullable, GetNullableInt(), GetInt()), Nothing)
                    Continue For
                End If
                If info.PropertyType Is GetType(String) Then
                    If Equals(info.Name, "FirstName") Then
                        info.SetValue(newObject, GetFirstName(currentGender), Nothing)
                        Continue For
                    End If
                    If Equals(info.Name, "LastName") Then
                        info.SetValue(newObject, GetLastName(), Nothing)
                        Continue For
                    End If
                    If Equals(info.Name, "SSN") Then
                        info.SetValue(newObject, GetSSN(), Nothing)
                        Continue For
                    End If
                    If Equals(info.Name, "Phone") OrElse Equals(info.Name, "PhoneNumberProperty") Then
                        info.SetValue(newObject, GetPhone(), Nothing)
                        Continue For
                    End If
                    If Equals(info.Name, "Email") Then
                        info.SetValue(newObject, GetEmail(), Nothing)
                        Continue For
                    End If
                    If Equals(info.Name, "Address") Then
                        info.SetValue(newObject, addrAdnCity.Item1, Nothing)
                        Continue For
                    End If
                    If Equals(info.Name, "City") Then
                        info.SetValue(newObject, addrAdnCity.Item2, Nothing)
                        Continue For
                    End If
                    If Equals(info.Name, "ProductName") Then
                        info.SetValue(newObject, productData.Name, Nothing)
                        Continue For
                    End If
                    If Equals(info.Name, "CustomerName") Then
                        info.SetValue(newObject, GetFirstName() & " " & GetLastName(), Nothing)
                        Continue For
                    End If
                    If Equals(info.Name, "Group") Then
                        info.SetValue(newObject, GetGroup(), Nothing)
                        Continue For
                    End If
                    If Equals(info.Name, "Title") Then
                        info.SetValue(newObject, GetTitle(), Nothing)
                        Continue For
                    End If
                    If Equals(info.Name, "Employer") Then
                        info.SetValue(newObject, GetEmployer(), Nothing)
                        Continue For
                    End If
                    If Equals(info.Name, "PasswordProperty") Then
                        info.SetValue(newObject, GetPassword(), Nothing)
                        Continue For
                    End If
                    If Equals(info.Name, "MultilineTextProperty") Then
                        info.SetValue(newObject, GetMultiLineString(), Nothing)
                        Continue For
                    End If
                    info.SetValue(newObject, GetString(), Nothing)
                    Continue For
                End If
                If IsPropertyOfType(info, GetType(Date), nullable) Then
                    If Equals(info.Name, "BirthDate") Then
                        info.SetValue(newObject, GetBirthDate(), Nothing)
                        Continue For
                    End If
                    If Equals(info.Name, "HireDate") Then
                        info.SetValue(newObject, GetHireDate(), Nothing)
                        Continue For
                    End If
                    info.SetValue(newObject, If(nullable, GetNullableDateTime(), GetDateTime()), Nothing)
                    Continue For
                End If
                If IsPropertyOfType(info, GetType(Boolean), nullable) Then
                    info.SetValue(newObject, If(nullable, GetNullableBool(), GetBool()), Nothing)
                    Continue For
                End If
                If IsPropertyOfType(info, GetType(Double), nullable) Then
                    info.SetValue(newObject, If(nullable, GetNullableDouble(), GetDouble()), Nothing)
                    Continue For
                End If
                If IsPropertyOfType(info, GetType(Decimal), nullable) Then
                    If Equals(info.Name, "Price") Then
                        info.SetValue(newObject, productData.Price, Nothing)
                        Continue For
                    End If
                    If Equals(info.Name, "Salary") Then
                        info.SetValue(newObject, GetSalary(), Nothing)
                        Continue For
                    End If
                    info.SetValue(newObject, If(nullable, GetNullableDecimal(), GetDecimal()), Nothing)
                    Continue For
                End If
                If IsPropertyOfType(info, GetType(Char), nullable) Then
                    info.SetValue(newObject, If(nullable, GetNullableChar(), GetChar()), Nothing)
                    Continue For
                End If
                If info.PropertyType Is GetType(Point) Then
                    info.SetValue(newObject, GetPoint(), Nothing)
                    Continue For
                End If
                If info.PropertyType Is GetType(CategoryData) Then
                    info.SetValue(newObject, productData.Category, Nothing)
                    Continue For
                End If
            Next
            Return newObject
        End Function
        Private Shared Function IsPropertyOfType(info As PropertyInfo, targetType As Type, <Out> ByRef nullable As Boolean) As Boolean
            nullable = IsNullableType(info.PropertyType)
            Dim type = If(nullable, GetNullableType(info.PropertyType), info.PropertyType)
            Return Equals(type, targetType)
        End Function
        Private Shared Function IsNullableType(propertyType As Type) As Boolean
            'VB Fix
            Return propertyType.IsGenericType AndAlso propertyType.GetGenericTypeDefinition().Name.Contains("Nullable")
        End Function
        Private Shared Function GetNullableType(propertyType As Type) As Type
            Return propertyType.GetGenericArguments()(0)
        End Function

        Private Shared Function GetDataTypeAttribute(info As PropertyInfo) As DataTypeAttribute
            For Each attr In info.GetCustomAttributes(False)
                Dim result As DataTypeAttribute = TryCast(attr, DataTypeAttribute)
                If result IsNot Nothing Then Return result
            Next
            Return Nothing
        End Function

        Public Shared Function ExtractTitles() As List(Of String)
            Dim titles As List(Of String) = New List(Of String)()
            Dim employees = DevExpress.DemoData.NWindDataProvider.Employees
            For Each employee As Employee In employees
                Dim title = employee.Title
                If Not titles.Contains(title) Then titles.Add(title)
            Next
            Return titles
        End Function
        Public Shared Function ExtractEmployers() As List(Of String)
            Dim employers As List(Of String) = New List(Of String)()
            Dim customers = NWindContext.Create().Customers.ToList()
            For Each customer As Customer In customers
                Dim employer = customer.CompanyName
                If Not employers.Contains(employer) Then employers.Add(employer)
            Next
            Return employers
        End Function
        Public Shared Function ExtractAddressAndCity() As List(Of Tuple(Of String, String))
            Dim addrList As List(Of Tuple(Of String, String)) = New List(Of Tuple(Of String, String))()
            Dim customers = NWindContext.Create().Customers.ToList()
            For Each customer As Customer In customers
                Dim addr = Tuple.Create(customer.Address, customer.City)
                If Not addrList.Contains(addr) Then addrList.Add(addr)
            Next
            Return addrList
        End Function
        Public Shared Function ExtractCategoryDataList() As List(Of CategoryData)
            Dim categoryData As List(Of CategoryData) = New List(Of CategoryData)()
            Dim categories = NWindContext.Create().Categories.ToList()
            For Each category As Category In categories
                categoryData.Add(New CategoryData() With {
                    .Name = category.CategoryName,
                    .Picture = category.Picture
                })
            Next
            Return categoryData
        End Function
        Public Shared Function ExtractProductDataList(categoriesList As List(Of CategoryData)) As List(Of ProductData)
            Dim productData As List(Of ProductData) = New List(Of ProductData)()

            Dim categoryProducts = NWindContext.Create().CategoryProducts.ToList()
            Dim rand = NonCryptographicRandom.Default
            For Each cp In categoryProducts
                productData.Add(New ProductData() With {
                    .Category = FindCategory(categoriesList, cp.CategoryName),
                    .Name = cp.ProductName,
                    .Price = rand.Next(20) + rand.Next(99) / 100D
                })
            Next
            Return productData
        End Function
        Private Shared Function FindCategory(categoriesList As List(Of CategoryData), name As String) As CategoryData
            For Each category As CategoryData In categoriesList
                If Equals(category.Name, name) Then Return category
            Next
            Return Nothing
        End Function
    End Class

    Public Class ProductData
        Public Property Name As String
        Public Property Category As CategoryData
        Public Property Price As Decimal
        Public Overrides Function ToString() As String
            Return Name
        End Function
    End Class
    Public Class CategoryData
        Implements IComparable, IComparable(Of CategoryData)
        Public Property Name As String
        Public Property Picture As Byte()
        Public Overrides Function ToString() As String
            Return Name
        End Function

#Region "IComparable Members"
        Public Function CompareTo(obj As Object) As Integer Implements IComparable.CompareTo
            If TypeOf obj Is CategoryData Then Return CompareTo(CType(obj, CategoryData))
            Return -1
        End Function
#End Region
#Region "IComparable<CategoryData> Members"
        Public Function CompareTo(other As CategoryData) As Integer Implements IComparable(Of CategoryData).CompareTo
            Return StringComparer.CurrentCulture.Compare(Name, other.Name)
        End Function
#End Region
    End Class
End Namespace
