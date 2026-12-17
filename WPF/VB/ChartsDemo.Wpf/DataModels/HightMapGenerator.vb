Imports System
Imports System.Runtime.InteropServices
Imports System.Windows
Imports System.Windows.Media
Imports System.Windows.Media.Imaging
Imports System.Windows.Resources
Imports System.Windows.Threading
Imports DevExpress.Utils

Namespace ChartsDemo

    Public Class HeightMapGenerator
        Private _MapValues As System.Windows.Media.DoubleCollection, _MapX As System.Windows.Media.DoubleCollection, _MapY As System.Windows.Media.DoubleCollection

        Public Property MapValues As DoubleCollection
            Get
                Return _MapValues
            End Get
            Private Set(value As DoubleCollection)
                _MapValues = value
            End Set
        End Property

        Public Property MapX As DoubleCollection
            Get
                Return _MapX
            End Get
            Private Set(value As DoubleCollection)
                _MapX = value
            End Set
        End Property

        Public Property MapY As DoubleCollection
            Get
                Return _MapY
            End Get
            Private Set(value As DoubleCollection)
                _MapY = value
            End Set
        End Property
        Public Shared ReadOnly Property HeightMapUri As Uri
            Get
                Return AssemblyHelper.GetResourceUri(GetType(RegularGridDataTab).Assembly, "/Data/Heightmap.jpg")
            End Get
        End Property

        Public Sub New()
            GenerateMap(HeightMapUri)
        End Sub

        Private Sub GenerateMap(uri As Uri)
            Dim ImageData As ImageData = New ImageData(uri)
            Dim pixels As PixelColor(,) = ImageData.GetPixels()

            Dim countX = pixels.GetLength(0)
            Dim countY = pixels.GetLength(1)

            Dim startX = 0
            Dim startY = 0
            Dim gridStep = 100
            Dim minY As Double = -300
            Dim maxY As Double = 3000

            Dim mapX As DoubleCollection = New DoubleCollection(countX)
            Dim mapY As DoubleCollection = New DoubleCollection(countY)
            Dim values As DoubleCollection = New DoubleCollection(countX * countY)
            Dim fullY = False
            For i = 0 To countX - 1
                mapX.Add(startX + i * gridStep)
                For j = 0 To countY - 1
                    If Not fullY Then mapY.Add(startY + j * gridStep)
                    Dim value = GetMapValue(pixels(i, j), minY, maxY)
                    values.Add(value)

                Next
                fullY = True
            Next
            Me.MapY = mapY
            Me.MapX = mapX
            MapValues = values
        End Sub

        Private Function GetMapValue(color As PixelColor, min As Double, max As Double) As Double
            Dim normalizedValue = color.Gray / 255R 'use 'd' for correct VB conversion
            Return min + normalizedValue * (max - min)
        End Function
    End Class


    <StructLayout(LayoutKind.Sequential, Pack:=1)>
    Public Structure PixelColor
        Public Blue As Byte
        Public Green As Byte
        Public Red As Byte
        Public Alpha As Byte

        'To avoid error in VB
        Private ReadOnly Property BlueInt As Integer
            Get
                Return Blue
            End Get
        End Property
        Private ReadOnly Property GreenInt As Integer
            Get
                Return Green
            End Get
        End Property
        Private ReadOnly Property RedInt As Integer
            Get
                Return Red
            End Get
        End Property

        Public ReadOnly Property Gray As Byte
            Get
                Return (BlueInt + GreenInt + RedInt) \ 3
            End Get
        End Property
    End Structure


    Public Class ImageData
        Private ReadOnly streamResourceInfo As StreamResourceInfo

        Public Sub New(uri As Uri)
            streamResourceInfo = Application.GetResourceStream(uri)
        End Sub
        Private Function GetPixels(source As BitmapSource) As PixelColor(,)
            If source.Format <> PixelFormats.Bgra32 Then source = New FormatConvertedBitmap(source, PixelFormats.Bgra32, Nothing, 0)
            Dim result = New PixelColor(source.PixelWidth - 1, source.PixelHeight - 1) {}
            Dim stride = source.PixelWidth * (source.Format.BitsPerPixel \ 8)
            CopyPixels(source, result, stride, 0)
            Return result
        End Function
        Private Sub CopyPixels(source As BitmapSource, pixels As PixelColor(,), stride As Integer, offset As Integer)
            Dim height = source.PixelHeight
            Dim width = source.PixelWidth
            Dim pixelBytes = New Byte(height * width * 4 - 1) {}
            source.CopyPixels(pixelBytes, stride, 0)
            Dim y0 = offset \ width
            Dim x0 = offset - width * y0
            For y = 0 To height - 1
                For x = 0 To width - 1
                    pixels(x + x0, y + y0) = New PixelColor With {
                        .Blue = pixelBytes((y * width + x) * 4 + 0),
                        .Green = pixelBytes((y * width + x) * 4 + 1),
                        .Red = pixelBytes((y * width + x) * 4 + 2),
                        .Alpha = pixelBytes((y * width + x) * 4 + 3)
                    }
                Next
            Next
        End Sub
        Private Sub DoEvents()
            Call Application.Current.Dispatcher.Invoke(DispatcherPriority.Background, New Action(Sub()
                                                                                                 End Sub))
        End Sub
        Public Function GetPixels() As PixelColor(,)
            Dim pixels = New PixelColor(-1, -1) {}
            Try
                Dim source As BitmapImage = New BitmapImage()
                source.BeginInit()
                source.StreamSource = streamResourceInfo.Stream
                source.EndInit()
                While source.IsDownloading
                    DoEvents()
                End While
                pixels = GetPixels(source)
            Catch
            End Try
            Return pixels
        End Function
    End Class

End Namespace
