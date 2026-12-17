Imports System.Collections.Generic
Imports System.Linq
Imports DevExpress.DemoData.Models.Vehicles

Namespace LayoutControlDemo
    Public Class Brand
        Public Property Name As String
        Public Property Image As Byte()
    End Class

    Public Class Vehicle
        Public Property Model As Model
        Public Property IsFirstInBrand As Boolean
        Public Property IsLastInBrand As Boolean
    End Class

    Public Class VehiclesViewModel
        Private _Items As System.Collections.Generic.List(Of Object)

        Public Property Items As List(Of Object)
            Get
                Return _Items
            End Get
            Private Set(value As List(Of Object))
                _Items = value
            End Set
        End Property

        Public Sub New()
            Items = New List(Of Object)()
            Using context = New VehiclesContext()
                Dim brands = context.Trademarks.OrderBy(Function(x) x.Name)
                For Each brand In brands
                    Dim cars = context.Models.Where(Function(x) x.TrademarkID = brand.ID).OrderBy(Function(x) x.Name)
                    If cars.Count() > 0 Then
                        Items.Add(New Brand() With {
                            .Name = brand.Name,
                            .Image = brand.Logo
                        })
                        Dim isFirstInBrand = True
                        For Each car In cars
                            Items.Add(New Vehicle() With {
                                .Model = car,
                                .IsFirstInBrand = isFirstInBrand
                            })
                            isFirstInBrand = False
                        Next
                        TryCast(Enumerable.Last(Items), Vehicle).IsLastInBrand = True
                    End If
                Next
            End Using
        End Sub
    End Class
End Namespace
