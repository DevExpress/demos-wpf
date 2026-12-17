Imports System
Imports System.IO
Imports System.Windows.Media
Imports System.Windows.Media.Imaging
Imports DevExpress.IconLibrary
Imports DevExpress.Xpf.Core

Namespace NavigationDemo.Utils
    Public Module ImageHelper
        Public Function GetEmployeeDepartmentImage(departmentName As String) As ImageSource
            Dim name = departmentName.ToLower()
            If name.Contains("administration") Then Return DXImageExtension.CreateImageSource("user", palette:=IconPalette.Neutral)
            If name.Contains("inventory") Then Return DXImageExtension.CreateImageSource("user_info")
            If name.Contains("manufacturing") Then Return DXImageExtension.CreateImageSource("user_case")
            If name.Contains("quality") Then Return DXImageExtension.CreateImageSource("user_lock")
            If name.Contains("research") Then Return DXImageExtension.CreateImageSource("graduation_cap", palette:=IconPalette.Neutral)
            If name.Contains("sales") Then Return DXImageExtension.CreateImageSource("user_green")
            Return Nothing
        End Function
    End Module
    Public Class PhotoInfo
        Private _Image As System.Windows.Media.ImageSource, _Uri As String, _Dimension As String, _Name As String, _Size As String
        Public Sub New(uri As String, rating As Integer)
            Image = New BitmapImage(New Uri(uri))
            Dimension = String.Format("{0}x{1}", Image.Width, Image.Height)
            Size = String.Format("{0} KB", (New FileInfo(uri).Length \ 1024).ToString())
            Name = Path.GetFileName(uri)
            Me.Uri = uri
            Me.Rating = rating
        End Sub

        Public Property Image As ImageSource
            Get
                Return _Image
            End Get
            Private Set(value As ImageSource)
                _Image = value
            End Set
        End Property

        Public Property Uri As String
            Get
                Return _Uri
            End Get
            Private Set(value As String)
                _Uri = value
            End Set
        End Property

        Public Property Dimension As String
            Get
                Return _Dimension
            End Get
            Private Set(value As String)
                _Dimension = value
            End Set
        End Property

        Public Property Name As String
            Get
                Return _Name
            End Get
            Private Set(value As String)
                _Name = value
            End Set
        End Property

        Public Property Size As String
            Get
                Return _Size
            End Get
            Private Set(value As String)
                _Size = value
            End Set
        End Property
        Public Overridable Property Rating As Integer
    End Class
End Namespace
