Imports System
Imports System.Globalization
Imports DevExpress.Xpf.Core

Namespace ChartsDemo
    Friend Class OptionsConverter
        Inherits ForwardOnlyValueConverter
        Public Overrides Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object
            If value Is Nothing Then Return Nothing
            Dim tabItem = CType(value, DXTabItem)
            Dim tabModule = CType(tabItem.Content, TabItemModule)
            If tabModule?.Options Is Nothing Then Return Nothing
            tabModule.Options.DataContext = tabModule.DataContext
            Return tabModule.Options
        End Function
    End Class
End Namespace
