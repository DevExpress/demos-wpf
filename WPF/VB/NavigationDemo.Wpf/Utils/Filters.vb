Imports System
Imports System.Drawing
Imports System.Drawing.Imaging
Imports System.IO

Namespace NavigationDemo.Utils
    Public Class FilterBase
        Public Overridable ReadOnly Property Name As String
            Get
                Return String.Empty
            End Get
        End Property
        Public Function ApplyFilter(uri As String, Optional size As System.Windows.Size? = Nothing) As System.Windows.Media.Imaging.BitmapImage
            Dim image = If(size.HasValue, ApplyMatrix(uri, Matrix, New Size(CInt(size.Value.Width), CInt(size.Value.Height))), ApplyMatrix(uri, Matrix))
            Return CreateWPFImage(image)
        End Function
        Protected Overridable ReadOnly Property Matrix As ColorMatrix
            Get
                Return New ColorMatrix()
            End Get
        End Property

        Protected Function ApplyMatrix(uri As String, matrix As ColorMatrix, Optional size As Size? = Nothing) As Image
            Dim src As Bitmap = If(size IsNot Nothing, New Bitmap(Image.FromFile(uri), size.Value), New Bitmap(uri))
            Dim dest As Bitmap = New Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb)
            Using graphics As Graphics = Graphics.FromImage(dest)
                Dim bmpAttributes As ImageAttributes = New ImageAttributes()
                bmpAttributes.SetColorMatrix(matrix)
                graphics.DrawImage(src, New Rectangle(0, 0, src.Width, src.Height), 0, 0, src.Width, src.Height, GraphicsUnit.Pixel, bmpAttributes)
            End Using
            src.Dispose()
            Return dest
        End Function

        Protected Function CreateWPFImage(image As Image) As System.Windows.Media.Imaging.BitmapImage
            Dim bitmapImage = New System.Windows.Media.Imaging.BitmapImage()
            bitmapImage.BeginInit()
            Dim stream = New MemoryStream()
            image.Save(stream, ImageFormat.Bmp)
            stream.Seek(0, SeekOrigin.Begin)
            bitmapImage.StreamSource = stream
            bitmapImage.EndInit()
            Return bitmapImage
        End Function

    End Class
    Public Class PolaroidFilter
        Inherits FilterBase
        Public Overrides ReadOnly Property Name As String
            Get
                Return "Polaroid"
            End Get
        End Property
        Protected Overrides ReadOnly Property Matrix As ColorMatrix
            Get
                Return New ColorMatrix(New Single()() {New Single() {1.438F, -0.062F, -0.062F, 0, 0}, New Single() {-0.122F, 1.378F, -0.122F, 0, 0}, New Single() {0.016F, -0.016F, 1.438F, 0, 0}, New Single() {0, 0, 0, 1, 0}, New Single() {0.03F, 0.05F, -0.2F, 0, 1}})
            End Get
        End Property
    End Class
    Public Class GrayScaleFilter
        Inherits FilterBase
        Public Overrides ReadOnly Property Name As String
            Get
                Return "GrayScale"
            End Get
        End Property
        Protected Overrides ReadOnly Property Matrix As ColorMatrix
            Get
                Return New ColorMatrix(New Single()() {New Single() {.3F, .3F, .3F, 0, 0}, New Single() {.59F, .59F, .59F, 0, 0}, New Single() {.11F, .11F, .11F, 0, 0}, New Single() {0, 0, 0, 1, 0}, New Single() {0, 0, 0, 0, 1}})
            End Get
        End Property
    End Class
    Public Class NegativeFilter
        Inherits FilterBase
        Public Overrides ReadOnly Property Name As String
            Get
                Return "Negative"
            End Get
        End Property
        Protected Overrides ReadOnly Property Matrix As ColorMatrix
            Get
                Return New ColorMatrix(New Single()() {New Single() {-1, 0, 0, 0, 0}, New Single() {0, -1, 0, 0, 0}, New Single() {0, 0, -1, 0, 0}, New Single() {0, 0, 0, 1, 0}, New Single() {1, 1, 1, 0, 1}})
            End Get
        End Property
    End Class
    Public Class SepiaFilter
        Inherits FilterBase
        Public Overrides ReadOnly Property Name As String
            Get
                Return "Sepia"
            End Get
        End Property
        Protected Overrides ReadOnly Property Matrix As ColorMatrix
            Get
                Return New ColorMatrix(New Single()() {New Single() {.393F, .349F, .272F, 0, 0}, New Single() {.769F, .686F, .534F, 0, 0}, New Single() {.189F, .168F, .131F, 0, 0}, New Single() {0, 0, 0, 1, 0}, New Single() {0, 0, 0, 0, 1}})
            End Get
        End Property
    End Class
    Public Class BGRFilter
        Inherits FilterBase
        Public Overrides ReadOnly Property Name As String
            Get
                Return "BGR"
            End Get
        End Property
        Protected Overrides ReadOnly Property Matrix As ColorMatrix
            Get
                Return New ColorMatrix(New Single()() {New Single() {0, 0, 1, 0, 0}, New Single() {0, 1, 0, 0, 0}, New Single() {1, 0, 0, 0, 0}, New Single() {0, 0, 0, 1, 0}, New Single() {0, 0, 0, 0, 1}})
            End Get
        End Property
    End Class
    Public Class GBRFilter
        Inherits FilterBase
        Public Overrides ReadOnly Property Name As String
            Get
                Return "GBR"
            End Get
        End Property
        Protected Overrides ReadOnly Property Matrix As ColorMatrix
            Get
                Return New ColorMatrix(New Single()() {New Single() {0, 1, 0, 0, 0}, New Single() {0, 0, 1, 0, 0}, New Single() {1, 0, 0, 0, 0}, New Single() {0, 0, 0, 1, 0}, New Single() {0, 0, 0, 0, 1}})
            End Get
        End Property
    End Class
    Public Class UniversalFilter
        Inherits FilterBase
        Public Sub New()
            r = CSharpImpl.__Assign(g, CSharpImpl.__Assign(b, 0))
        End Sub
        Private r, g, b As Integer
        Public Overloads Function ApplyFilter(uri As String, r As Integer, g As Integer, b As Integer) As System.Windows.Media.Imaging.BitmapImage
            Me.r = r
            Me.g = g
            Me.b = b
            Dim image = ApplyMatrix(uri, Matrix)
            Return CreateWPFImage(image)
        End Function
        Public Overrides ReadOnly Property Name As String
            Get
                Return "Universal"
            End Get
        End Property
        Protected Overrides ReadOnly Property Matrix As ColorMatrix
            Get
                Return New ColorMatrix(New Single()() {New Single() {1 + r / 255.0F, 0, 0, 0, 0}, New Single() {0, 1 + g / 255.0F, 0, 0, 0}, New Single() {0, 0, 1 + b / 255.0F, 0, 0}, New Single() {0, 0, 0, 1, 0}, New Single() {0.1F, 0.1F, 0.1F, 0, 1}})
            End Get
        End Property

        Private Class CSharpImpl
            <Obsolete("Please refactor calling code to use normal Visual Basic assignment")>
            Shared Function __Assign(Of T)(ByRef target As T, value As T) As T
                target = value
                Return value
            End Function
        End Class
    End Class
    Public Class ContrastFilter
        Inherits FilterBase
        Public Sub New()
            scale = CSharpImpl.__Assign(translate, 0)
        End Sub
        Private scale As Single
        Private translate As Single
        Public Overrides ReadOnly Property Name As String
            Get
                Return "Contrast"
            End Get
        End Property
        Public Overloads Function ApplyFilter(uri As String, val As Integer) As System.Windows.Media.Imaging.BitmapImage
            scale = val
            translate = (-.5F * scale + .5F) * 255.0F
            Dim image = ApplyMatrix(uri, Matrix)
            Return CreateWPFImage(image)
        End Function
        Protected Overrides ReadOnly Property Matrix As ColorMatrix
            Get
                Return New ColorMatrix(New Single()() {New Single() {1 + scale / 100, 0, 0, 0, translate}, New Single() {0, 1 + scale / 100, 0, 0, translate}, New Single() {0, 0, 1 + scale / 100, 0, translate}, New Single() {0, 0, 0, 1, 0}, New Single() {0, 0, 0, 0, 1}})
            End Get
        End Property

        Private Class CSharpImpl
            <Obsolete("Please refactor calling code to use normal Visual Basic assignment")>
            Shared Function __Assign(Of T)(ByRef target As T, value As T) As T
                target = value
                Return value
            End Function
        End Class
    End Class
End Namespace
