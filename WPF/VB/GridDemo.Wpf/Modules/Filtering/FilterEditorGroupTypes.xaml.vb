Imports System.Windows.Controls
Imports DevExpress.Xpf.Core.FilteringUI

Namespace GridDemo.Filtering
    Public Partial Class FilterEditorGroupTypes
        Inherits UserControl
        Public Sub New()
            InitializeComponent()
        End Sub

#Region "!"
        Private Sub OnQueryGroupTypes(sender As Object, e As QueryGroupTypesEventArgs)
            e.AllowNotOr = False
            e.AllowOr = False
        End Sub
#End Region
    End Class
End Namespace
