Imports System
Imports System.Globalization
Imports System.Windows.Data

Namespace GridDemo
    Public Partial Class CheckBoxColumn
        Inherits GridDemoModule
        Public Sub New()
            InitializeComponent()
            MainWindow.CommonRibbon.ExportGrid = grid
            MainWindow.CommonRibbon.ReportService = rmsCheckBoxColumn
        End Sub
    End Class

    Public Class ProductIdToImageConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Dim categoryId = 0
            If value Is Nothing OrElse Not Integer.TryParse(value.ToString(), categoryId) Then Return Nothing
            Select Case categoryId
                Case 1
                    Return GetProductImage("Beverages")
                Case 2
                    Return GetProductImage("Condiments")
                Case 3
                    Return GetProductImage("Confections")
                Case 4
                    Return GetProductImage("DairyProducts")
                Case 5
                    Return GetProductImage("GrainsCereals")
                Case 6
                    Return GetProductImage("MeatPoultry")
                Case 7
                    Return GetProductImage("Produce")
                Case 8
                    Return GetProductImage("Seafood")
                Case Else
                    Return Nothing
            End Select
        End Function

        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
End Namespace
