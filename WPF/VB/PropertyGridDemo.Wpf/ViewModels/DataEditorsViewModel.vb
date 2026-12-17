Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports System.Data
Imports System.Linq
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Data

Namespace PropertyGridDemo

    Public Class DataEditorsViewModel
        Private dataField As DynamicallyAssignDataEditorsData
        Public ReadOnly Property Data As DynamicallyAssignDataEditorsData
            Get
                If dataField Is Nothing Then dataField = New DynamicallyAssignDataEditorsData()
                Return dataField
            End Get
        End Property
        Public ReadOnly Property Properties As IEnumerable(Of PropertyDescriptor)
            Get
                Return TypeDescriptor.GetProperties(dataField).Cast(Of PropertyDescriptor)()
            End Get
        End Property
        Public Shared ReadOnly PalleteSizesStatic As String() = New String() {"4x4", "10x10", "16x16", "20x20", "25x25"}
        Public ReadOnly Property PalleteSizes As String()
            Get
                Return PalleteSizesStatic
            End Get
        End Property
    End Class
    Public Class DynamicallyAssignDataEditorsTemplateSelector
        Inherits DataTemplateSelector
        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim element = CType(container, FrameworkElement)
            Dim resource As DataTemplate = TryCast(element.TryFindResource(GetTemplateName(CType(item, PropertyDescriptor))), DataTemplate)
            Return If(resource, MyBase.SelectTemplate(item, container))
        End Function
        Public Shared Function GetTemplateName([property] As PropertyDescriptor) As String
            Dim displayAttribute = CType([property].Attributes(GetType(DisplayAttribute)), DisplayAttribute)
            Return If(displayAttribute.GetDescription(), displayAttribute.GetName())
        End Function
    End Class
    Public Class PropertyDescriptorToDisplayNameConverter
        Implements IValueConverter
        Private Function Convert(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.Convert
            Dim [property] = CType(value, PropertyDescriptor)
            Dim displayAttribute = CType([property].Attributes(GetType(DisplayAttribute)), DisplayAttribute)
            Return displayAttribute.GetName()
        End Function
        Private Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
End Namespace
