Imports System
Imports System.Windows
Imports System.Windows.Data

Namespace RibbonDemo
    Public Class EnumValueToImageSourceConverter
        Implements IValueConverter
        Public Property Prefix As String
        Public Property Folder As String
        Public Property Suffix As String
        Public Property EnumType As Type

        Public Sub New()
            Prefix = CSharpImpl.__Assign(Folder, CSharpImpl.__Assign(Suffix, String.Empty))
        End Sub

        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.Convert
            If value Is Nothing Then Return DependencyProperty.UnsetValue
            Dim fileName = String.Format("{0}/{1}{2}{3}", Folder, Prefix, [Enum].GetName(EnumType, value), Suffix)
            Return New Uri(String.Format("/RibbonDemo;component/Images/{0}.png", fileName), UriKind.Relative)
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function

        Private Class CSharpImpl
            <Obsolete("Please refactor calling code to use normal Visual Basic assignment")>
            Shared Function __Assign(Of T)(ByRef target As T, value As T) As T
                target = value
                Return value
            End Function
        End Class
    End Class
    Public Class TextMarkerStyleValueToImageSourceConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.Convert
            If value Is Nothing Then Return DependencyProperty.UnsetValue
            Dim fileName = String.Format("Bullets-{0}-76x76", [Enum].GetName(GetType(TextMarkerStyle), value))
            Return New Uri(String.Format("/RibbonDemo;component/Images/Icons/{0}.png", fileName), UriKind.Relative)
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As Globalization.CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
End Namespace
