Imports System
Imports System.Globalization
Imports System.Text.RegularExpressions
Imports System.Windows.Data
Imports DevExpress.IconLibrary
Imports DevExpress.Xpf.Core
Imports EditorsDemo.Utils

Namespace EditorsDemo
    Public Class GroupNameToImageConverter
        Implements IValueConverter
        Private Shared _Instance As EditorsDemo.GroupNameToImageConverter
        Shared Sub New()
            Instance = New GroupNameToImageConverter()
        End Sub

        Public Shared Property Instance As GroupNameToImageConverter
            Get
                Return _Instance
            End Get
            Private Set(value As GroupNameToImageConverter)
                _Instance = value
            End Set
        End Property

        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Dim group = If(value IsNot Nothing, value.ToString().ToLower(), String.Empty)
            If group.Contains("administration") Then Return DXImageExtension.CreateImageSource("user", palette:=IconPalette.Neutral)
            If group.Contains("inventory") Then Return DXImageExtension.CreateImageSource("user_info")
            If group.Contains("manufacturing") Then Return DXImageExtension.CreateImageSource("user_case")
            If group.Contains("quality") Then Return DXImageExtension.CreateImageSource("user_lock")
            If group.Contains("research") Then Return DXImageExtension.CreateImageSource("graduation_cap", palette:=IconPalette.Neutral)
            If group.Contains("sales") Then Return DXImageExtension.CreateImageSource("user_green")
            Return Nothing
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
    Public Class ProductItemToImageConverter
        Implements IValueConverter
        Private Shared _Instance As EditorsDemo.ProductItemToImageConverter

        Shared Sub New()
            Instance = New ProductItemToImageConverter()
        End Sub

        Public Shared Property Instance As ProductItemToImageConverter
            Get
                Return _Instance
            End Get
            Private Set(value As ProductItemToImageConverter)
                _Instance = value
            End Set
        End Property

        Private ReadOnly regex As Regex = New Regex("[^A-Z]+", RegexOptions.IgnoreCase Or RegexOptions.Compiled)

        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Dim category = If(value IsNot Nothing, value.ToString(), String.Empty)
            Return If(Not String.IsNullOrEmpty(category), GetProductImage(Clear(category)), Nothing)
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function

        Private Function Clear(category As String) As String
            Return regex.Replace(category, "")
        End Function
    End Class
End Namespace
