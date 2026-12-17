Imports System.Windows
Imports System.Windows.Controls
Imports DevExpress.Xpf.Core

Namespace DialogsDemo
    Public Class ThemedWindowHeaderItemContainerStyleSelector
        Inherits StyleSelector
        Public Overrides Function SelectStyle(item As Object, container As DependencyObject) As Style
            Return If(SelectStyle(TryCast(item, BaseHeaderItemModel), TryCast(container, HeaderItemControl)), MyBase.SelectStyle(item, container))
        End Function
        Protected Overloads Function SelectStyle(item As BaseHeaderItemModel, container As HeaderItemControl) As Style
            Return TryCast(container.TryFindResource(item.ResourceKey), Style)
        End Function
    End Class
End Namespace
