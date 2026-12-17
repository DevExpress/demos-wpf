Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows.Media.Imaging
Imports System.Windows.Media.Media3D
Imports DevExpress.Mvvm
Imports DevExpress.Mvvm.POCO

Namespace ChartsDemo

    Public Class DataPoint3DBindingViewModel

        Private _FunctionItemsData As System.Collections.Generic.List(Of ChartsDemo.Function3DItemData)
        Private Shared Function CreateFunctionItemsData() As List(Of Function3DItemData)
            Dim functions = New Func(Of Double, Double, Point3D)() {AddressOf CalculateFirstValue, AddressOf CalculateSecondValue, AddressOf CalculateThirdValue, AddressOf CalculateFourthValue, AddressOf CalculateFifthValue}
            Dim images = Enumerable.Range(1, 5).[Select](Function(x) CreateFunctionImage(x))
            Return functions.Zip(images, Function(func, image) New Function3DItemData With {
                .Image = image,
                .Points = CreatePoints(func)
            }).ToList()
        End Function
        Private Shared Function Sinc(x As Double) As Double
            Return If(x <> 0, Math.Sin(x), 1)
        End Function
        Private Shared Function CalculateFirstValue(x As Double, y As Double) As Point3D
            x *= UnitFactor
            y *= UnitFactor
            Dim value = Sinc(Math.Sin(Math.Pow(Math.Pow(x, 6) + Math.Pow(y, 6), 1.0R / 6.0R))) * 5
            Return New Point3D(x, y, value)
        End Function
        Private Shared Function CalculateSecondValue(x As Double, y As Double) As Point3D
            x *= UnitFactor
            y *= UnitFactor
            Dim square = Math.Sqrt(x * x + y * y)
            Dim value = square * Sinc(square) * 0.2
            Return New Point3D(x, y, value)
        End Function
        Private Shared Function CalculateThirdValue(x As Double, y As Double) As Point3D
            x *= UnitFactor / 2
            y *= UnitFactor / 2
            Dim value = Math.Sin(x) * Math.Cos(y) * 2
            Return New Point3D(x, y, value)
        End Function
        Private Shared Function CalculateFourthValue(x As Double, y As Double) As Point3D
            Dim theta = Math.Atan2(y, x)
            Dim r = x * x + y * y
            Dim z = Math.Exp(-r) * Math.Sin(2 * Math.PI * Math.Sqrt(r)) * Math.Cos(3 * theta)
            Return New Point3D(x, y, z)
        End Function
        Private Shared Function CalculateFifthValue(x As Double, y As Double) As Point3D
            x *= 3
            y *= 3
            Dim z = Math.Sin(x * y)
            Return New Point3D(x, y, z)
        End Function
        Private Shared Function CreatePoints(valueCalculator As Func(Of Double, Double, Point3D)) As List(Of Point3D)
            Dim points As List(Of Point3D) = New List(Of Point3D)()
            Dim x As Double = -1

            While x < 1
                Dim y As Double = -1

                While y < 1
                    points.Add(valueCalculator(x, y))
                    y += 0.017
                End While

                x += 0.017
            End While
            Return points
        End Function

        Public Shared Function Create() As DataPoint3DBindingViewModel
            Return ViewModelSource.Create(Function() New DataPoint3DBindingViewModel())
        End Function

        Const UnitFactor As Double = 15

        Public Property FunctionItemsData As List(Of Function3DItemData)
            Get
                Return _FunctionItemsData
            End Get
            Private Set(value As List(Of Function3DItemData))
                _FunctionItemsData = value
            End Set
        End Property
        Public Overridable Property [Function] As Function3DItemData

        Protected Sub New()
            FunctionItemsData = CreateFunctionItemsData()
            [Function] = FunctionItemsData(3)
        End Sub
    End Class


    Public Class Function3DItemData
        Inherits BindableBase
        Private pointsField As List(Of Point3D)
        Private imageField As BitmapImage

        Public Property Points As List(Of Point3D)
            Get
                Return pointsField
            End Get
            Set(value As List(Of Point3D))
                SetProperty(pointsField, value, Function() Points)
            End Set
        End Property
        Public Property Image As BitmapImage
            Get
                Return imageField
            End Get
            Set(value As BitmapImage)
                SetProperty(imageField, value, Function() Image)
            End Set
        End Property
    End Class


    Public Module Chart3DUtils
        Public Function CreateSize3D(x As Double, y As Double, z As Double) As Size3D
            Return New Size3D(x, y, z)
        End Function
        Public Function CreateFunctionImage(index As Integer) As BitmapImage
            Dim uriStr = String.Format("/ChartsDemo;component/Images/Functions/{0}.png", index)
            Return New BitmapImage(New Uri(uriStr, UriKind.RelativeOrAbsolute))
        End Function
    End Module

End Namespace
