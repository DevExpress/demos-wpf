Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports DevExpress.Data.Utils
Imports DevExpress.Xpf.Core.Native

#If NET
Imports Microsoft.EntityFrameworkCore
#Else
using System.Data.Entity;
#End If

Namespace DevExpress.DemoData
    Public Class VehiclesData
        Public Shared Function GetData() As List(Of OrderItem)
            Return InitOrdersData(10000, 3 * 365)
        End Function
        Public Class OrderItem
            Friend Model As Model
            Public Sub New(model As Model, days As Integer, rnd As NonCryptographicRandom, id As Integer)
                Me.Model = model
                ModelPrice = model.Price
                Trademark = model.Trademark
                Name = model.Name
                Modification = model.Modification
                Category = model.Category
                MPGCity = model.MPGCity
                MPGHighway = model.MPGHighway
                Doors = model.Doors
                BodyStyle = model.BodyStyle.ToString()
                Cylinders = model.Cylinders
                Horsepower = model.Horsepower
                Torque = model.Torque
                TransmissionSpeeds = model.TransmissionSpeeds
                TransmissionType = model.TransmissionType
                InStock = model.InStock

                SalesDate = Date.Now.AddDays(-rnd.Next(days))
                SalesDateOnly = SalesDate.ToDateOnly()
                Discount = Math.Round(0.05 * rnd.Next(4), 2)
                OrderID = id
            End Sub
            Public Property OrderID As Integer
            Public Property SalesDate As Date
            Public Property SalesDateOnly As DateOnly
            Public Property Discount As Double
            Public Property ModelPrice As Decimal
            Public Property Trademark As String
            Public Property Name As String
            Public Property Modification As String
            Public Property Category As Integer
            Public Property MPGCity As Integer?
            Public Property MPGHighway As Integer?
            Public Property Doors As Integer
            Public Property BodyStyle As String
            Public Property Cylinders As Integer
            Public Property Horsepower As String
            Public Property Torque As String
            Public Property TransmissionSpeeds As Integer
            Public Property TransmissionType As Integer
            Public Property InStock As Boolean
        End Class
        Public Class Model
            Public Property ID As Integer
            Public Property Trademark As String
            Public Property Name As String
            Public Property Modification As String
            Public Property Category As Integer
            Public Property Price As Decimal
            Public Property MPGCity As Integer?
            Public Property MPGHighway As Integer?
            Public Property Doors As Integer
            Public Property BodyStyle As String
            Public Property Cylinders As Integer
            Public Property Horsepower As String
            Public Property Torque As String
            Public Property TransmissionSpeeds As Integer
            Public Property TransmissionType As Integer
            Public Property Description As String
            Public Property DeliveryDate As Date
            Public Property InStock As Boolean
        End Class
        Public Shared Function InitOrdersData(itemCount As Integer, dataInterval As Integer) As List(Of OrderItem)
            Dim rnd = NonCryptographicRandom.Default
            Dim listModels = InitDataCore(1)
            Dim orders As List(Of OrderItem) = New List(Of OrderItem)()
            Dim averagePrice As Decimal = Enumerable.Select(Of Model, Global.System.[Decimal])(listModels, CType(Function(x) CDec(x.Price), Func(Of Model, Decimal))).Average()
            Dim averageOrders = itemCount \ listModels.Count
            For Each model As Model In listModels
                For i As Integer = 0 To averageOrders * averagePrice / model.Price - 1
                    orders.Add(New OrderItem(model, dataInterval, rnd, i + 1))
                Next
            Next
            Return orders
        End Function
        Private Shared Function InitDataCore(dataInterval As Integer) As List(Of Model)
            Dim rnd = NonCryptographicRandom.Default
            Dim listModels = New List(Of Model)()

            Dim vehiclesContext = New Models.Vehicles.VehiclesContext()
            vehiclesContext.Models.Load()
            vehiclesContext.BodyStyles.Load()
            vehiclesContext.Categories.Load()
            vehiclesContext.Trademarks.Load()
            vehiclesContext.TransmissionTypes.Load()

            Enumerable.ToList(vehiclesContext.Models.Local).ForEach(Sub(source) listModels.Add(New Model() With {
                .ID = source.ID,
                .Trademark = source.TrademarkName,
                .Name = source.Name,
                .Modification = source.Modification,
                .Category = source.CategoryID,
                .Price = source.Price,
                .MPGCity = source.MPGCity,
                .MPGHighway = source.MPGHighway,
                .Doors = source.Doors,
                .BodyStyle = source.BodyStyleName,
                .Cylinders = source.Cylinders,
                .Horsepower = source.Horsepower,
                .Torque = source.Torque,
                .TransmissionSpeeds = Convert.ToInt32(source.TransmissionSpeeds),
                .TransmissionType = source.TransmissionTypeID,
                .Description = source.Description,
                .DeliveryDate = Date.Now.AddDays(rnd.Next(dataInterval)),
                .InStock = rnd.Next(100) < 95
            }))
            Return listModels
        End Function
    End Class
End Namespace
