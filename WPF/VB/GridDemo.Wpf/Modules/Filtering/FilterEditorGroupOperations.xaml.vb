Imports System.Windows.Controls
Imports DevExpress.Xpf.Core.FilteringUI

Namespace GridDemo.Filtering
    Public Partial Class FilterEditorGroupOperations
        Inherits UserControl
        Public Sub New()
            InitializeComponent()
        End Sub

#Region "!"
        Private Sub OnQueryGroupOperations(sender As Object, e As QueryGroupOperationsEventArgs)
            e.AllowAddCustomExpression = False
        End Sub
#End Region
    End Class
End Namespace
