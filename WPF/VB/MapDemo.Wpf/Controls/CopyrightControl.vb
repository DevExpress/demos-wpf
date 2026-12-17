Imports System.Windows

Namespace MapDemo
    Public Enum ProviderName
        Azure
        Osm
        None
    End Enum
    Public Class CopyrightControl
        Inherits VisibleControl
        Public Shared ReadOnly ProviderNameProperty As DependencyProperty = DependencyProperty.Register("ProviderName", GetType(ProviderName), GetType(CopyrightControl), New PropertyMetadata(ProviderName.None))

        Public Property ProviderName As ProviderName
            Get
                Return GetValue(ProviderNameProperty)
            End Get
            Set(value As ProviderName)
                SetValue(ProviderNameProperty, value)
            End Set
        End Property

        Public Sub New()
            DefaultStyleKey = GetType(CopyrightControl)
        End Sub
    End Class
End Namespace
