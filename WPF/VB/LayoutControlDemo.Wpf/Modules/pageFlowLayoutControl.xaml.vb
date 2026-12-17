Imports System.Windows
Imports DevExpress.Xpf.Editors

Namespace LayoutControlDemo
    Public Partial Class pageFlowLayoutControl
        Inherits LayoutControlDemoModule
        Public Sub New()
            InitializeComponent()
        End Sub
        Private Sub StretchContentCheckBox_Checked(sender As Object, e As RoutedEventArgs)
            For Each child In layoutItems.GetLogicalChildren(False)
                child.Width = Double.NaN
            Next
        End Sub
        Private Sub AllowLayerSizing_EditValueChanged(sender As Object, e As EditValueChangedEventArgs)
            layoutItems.ShowLayerSeparators = CBool(e.NewValue)
            layoutItems.AllowLayerSizing = CBool(e.NewValue)
        End Sub
    End Class
End Namespace
