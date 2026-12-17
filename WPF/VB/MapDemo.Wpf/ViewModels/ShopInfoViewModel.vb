Imports System.Collections.Generic
Imports DevExpress.Mvvm.DataAnnotations
Imports DevExpress.Xpf.Map

Namespace MapDemo
    <POCOViewModel>
    Public Class ShopInfoViewModel
        Public Overridable Property Name As String
        Public Overridable Property Phone As String
        Public Overridable Property Fax As String
        Public Overridable Property Address As String
        Public Overridable Property Sales As Double
        Public Overridable Property ShopLocation As GeoPoint

        Private Shared Function ConvertShopNameToFilePath(ShopName As String) As String
            Dim result = ShopName.Replace(" ", "")
            result = "../Images/Shops/" & result.Replace("-", "") & ".png"
            Return result
        End Function

        Private statistics As Dictionary(Of String, Double) = New Dictionary(Of String, Double)()
        Private ReadOnly imagePathField As String

        Public Sub New(Name As String, Address As String, Phone As String, Fax As String)
            Me.Name = Name
            Me.Address = Address
            Me.Phone = Phone
            Me.Fax = Fax
            imagePathField = ConvertShopNameToFilePath(Name)
        End Sub

        Public ReadOnly Property ImagePath As String
            Get
                Return imagePathField
            End Get
        End Property

        Public Sub AddProductGroup(groupName As String, sales As Double)
            statistics(groupName) = sales
            Me.Sales += sales
        End Sub
        Public Function GetSalesByProductGroup(groupName As String) As Double
            Dim value As Double
            Return If(statistics.TryGetValue(groupName, value), value, 0.0)
        End Function
    End Class
End Namespace
