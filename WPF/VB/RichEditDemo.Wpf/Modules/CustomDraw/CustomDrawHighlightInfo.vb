Imports System.Windows.Media
Imports DevExpress.XtraRichEdit.API.Native

Namespace RichEditDemo
    Public Enum CustomDrawHighlightType
        Fill
        Outline
    End Enum
    Public Class CustomDrawHighlightInfo
        Private _HighlightRange As DevExpress.XtraRichEdit.API.Native.FixedRange, _HighlightType As RichEditDemo.CustomDrawHighlightType, _HighlightColor As System.Windows.Media.Color

        Public Property HighlightRange As FixedRange
            Get
                Return _HighlightRange
            End Get
            Private Set(value As FixedRange)
                _HighlightRange = value
            End Set
        End Property

        Public Property HighlightType As CustomDrawHighlightType
            Get
                Return _HighlightType
            End Get
            Private Set(value As CustomDrawHighlightType)
                _HighlightType = value
            End Set
        End Property

        Public Property HighlightColor As Color
            Get
                Return _HighlightColor
            End Get
            Private Set(value As Color)
                _HighlightColor = value
            End Set
        End Property

        Public Sub New(highlightedRange As FixedRange, highlightType As CustomDrawHighlightType, highlightColor As Color)
            HighlightRange = highlightedRange
            Me.HighlightType = highlightType
            Me.HighlightColor = highlightColor
        End Sub
    End Class
End Namespace
