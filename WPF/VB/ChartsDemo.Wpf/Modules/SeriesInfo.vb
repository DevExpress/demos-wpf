Imports System.Windows
Imports System.Windows.Markup

Namespace ChartsDemo
    <ContentProperty("SeriesTemplate")>
    Public Class SeriesInfo
        Inherits DependencyObject
        Public Shared ReadOnly DataSourceProperty As DependencyProperty = DependencyProperty.Register("DataSource", GetType(Object), GetType(SeriesInfo), New PropertyMetadata(Nothing))
        Public Shared ReadOnly ContentProperty As DependencyProperty = DependencyProperty.Register("Content", GetType(String), GetType(SeriesInfo), New PropertyMetadata(Nothing))
        Public Shared ReadOnly SeriesTemplateProperty As DependencyProperty = DependencyProperty.Register("SeriesTemplate", GetType(DataTemplate), GetType(SeriesInfo), New PropertyMetadata(Nothing))
        Public Shared ReadOnly DiagramTypeProperty As DependencyProperty = DependencyProperty.Register("DiagramType", GetType(DiagramType), GetType(SeriesInfo), New PropertyMetadata(DiagramType.XY))

        Public Property Content As String
            Get
                Return CStr(GetValue(ContentProperty))
            End Get
            Set(value As String)
                SetValue(ContentProperty, value)
            End Set
        End Property
        Public Property DataSource As Object
            Get
                Return GetValue(DataSourceProperty)
            End Get
            Set(value As Object)
                SetValue(DataSourceProperty, value)
            End Set
        End Property
        Public Property SeriesTemplate As DataTemplate
            Get
                Return CType(GetValue(SeriesTemplateProperty), DataTemplate)
            End Get
            Set(value As DataTemplate)
                SetValue(SeriesTemplateProperty, value)
            End Set
        End Property
        Public Property DiagramType As DiagramType
            Get
                Return GetValue(DiagramTypeProperty)
            End Get
            Set(value As DiagramType)
                SetValue(DiagramTypeProperty, value)
            End Set
        End Property
    End Class

    Public Enum DiagramType
        XY
        Simple
        Radar
        Polar
        XY3D
    End Enum
End Namespace
