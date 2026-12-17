Imports System.Windows
Imports System.Windows.Controls

Namespace BarsDemo
    Public Class CommandTemplateSelector
        Inherits DataTemplateSelector
        Public Property SubItemTemplate As DataTemplate
        Public Property ItemTemplate As DataTemplate
        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            If item IsNot Nothing AndAlso TypeOf item Is BarButtonInfo Then
                If TypeOf item Is GroupBarButtonInfo Then
                    Return SubItemTemplate
                Else
                    Return ItemTemplate
                End If
            End If
            Return Nothing
        End Function
    End Class
End Namespace
