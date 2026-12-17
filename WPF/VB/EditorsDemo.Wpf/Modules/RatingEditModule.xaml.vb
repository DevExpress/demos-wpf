Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Windows.Data
Imports System.Windows.Markup
Imports System.Windows.Media
Imports DevExpress.Data.Utils
Imports DevExpress.DemoData.Models.Vehicles

Namespace EditorsDemo
    Public Partial Class RatingEditModule
        Inherits EditorsDemoModule
        Public Sub New()
            InitializeComponent()
        End Sub
    End Class
    Public Class RatingEditViewModel
        Public Overridable Property Background As Color
        Public Overridable Property HoverBackground As Color
        Public Overridable Property SelectedBackground As Color
        Public Overridable Property Cars As List(Of CarRating)
        Public Overridable Property SelectedCar As CarRating
        Public Sub New()
            Background = Colors.Transparent
            HoverBackground = Colors.Transparent
            SelectedBackground = Colors.Transparent
            CreateCarsSource()
            SelectedCar = Cars(0)
        End Sub

        Private Sub CreateCarsSource()
            Dim carsSource = New VehiclesContext().Models.ToList()
            Dim cars As List(Of CarRating) = New List(Of CarRating)()
            Dim rand = NonCryptographicRandom.Default
            For Each car In carsSource
                cars.Add(New CarRating() With {
                    .Car = car,
                    .SpeedRating = rand.Next(5, 10),
                    .ComfortRating = rand.Next(5, 10),
                    .QualityRating = rand.Next(5, 10),
                    .PriceRating = rand.Next(5, 10)
                })
            Next
            Me.Cars = cars
        End Sub
    End Class
    Public Class ColorDisplayTextConverter
        Inherits MarkupExtension
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            If CType(value, Color) = Colors.Transparent Then Return "Automatic"
            Return Nothing
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
        Public Overrides Function ProvideValue(serviceProvider As IServiceProvider) As Object
            Return New ColorDisplayTextConverter()
        End Function
    End Class
    Public Class IsNullColorConverter
        Inherits MarkupExtension
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Return CType(value, Color) = Colors.Transparent
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
        Public Overrides Function ProvideValue(serviceProvider As IServiceProvider) As Object
            Return New IsNullColorConverter()
        End Function
    End Class
    Public Class ColorToBrushConverter
        Inherits MarkupExtension
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Return If(value Is Nothing, Nothing, New SolidColorBrush(CType(value, Color)))
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
        Public Overrides Function ProvideValue(serviceProvider As IServiceProvider) As Object
            Return New ColorToBrushConverter()
        End Function
    End Class
    Public Class CarRating
        Public Property Car As Model
        Public Property SpeedRating As Double
        Public Property ComfortRating As Double
        Public Property QualityRating As Double
        Public Property PriceRating As Double
    End Class
End Namespace
