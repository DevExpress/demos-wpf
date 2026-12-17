Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Linq
Imports System.Windows.Media
Imports System.Windows.Media.Imaging

Namespace CommonDemo.Helpers
    Public Module ImageHelper
        Public Function GetJPGPhotos(directoryPath As String) As IEnumerable(Of PhotoData)
            Return Directory.GetFiles(directoryPath, "*.jpg").[Select](New Func(Of String, PhotoData)(AddressOf GetJPGPhoto))
        End Function
        Public Function GetJPGPhoto(photoPath As String) As PhotoData
            Return New PhotoData(photoPath)
        End Function
    End Module
    Public Class ImagesHelper
        Public Shared Function GetWebIcon(icon As String) As ImageSource
            Return New BitmapImage(New Uri("/DialogsDemo;component/Images/TabControl/" & icon, UriKind.Relative))
        End Function
    End Class
    Public Class PhotoData
        Private _Photo As System.Windows.Media.Imaging.BitmapImage, _PhotoName As String

        Public Property Photo As BitmapImage
            Get
                Return _Photo
            End Get
            Private Set(value As BitmapImage)
                _Photo = value
            End Set
        End Property

        Public Property PhotoName As String
            Get
                Return _PhotoName
            End Get
            Private Set(value As String)
                _PhotoName = value
            End Set
        End Property

        Public Sub New(photoPath As String)
            Photo = New BitmapImage(New Uri(photoPath))
            PhotoName = Path.GetFileNameWithoutExtension(photoPath)
        End Sub
    End Class
End Namespace
