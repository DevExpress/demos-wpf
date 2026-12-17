Imports System
Imports System.Collections.Generic
Imports System.Windows
Imports System.Windows.Media
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.Grid

Namespace NavigationDemo
    Public Class SolutionNodeImageSelector
        Inherits TreeListNodeImageSelector
        Shared Sub New()
            ImageCache = New Dictionary(Of TypeNode, ImageSource)()
        End Sub
        Private Shared ReadOnly ImageCache As Dictionary(Of TypeNode, ImageSource)
        Public Overrides Function [Select](rowData As TreeList.TreeListRowData) As ImageSource
            Dim solutionNode As SolutionNode = TryCast(rowData.Row, SolutionNode)
            Return If(solutionNode Is Nothing, Nothing, GetImageByTypeNode(solutionNode.TypeNode))
        End Function
        Public Shared Function GetImageByTypeNode(typeNode As TypeNode) As ImageSource
            Dim value As ImageSource
            If ImageCache.TryGetValue(typeNode, value) Then Return value
            Dim extension = New SvgImageSourceExtension() With {
                .Uri = New Uri(GetImagePathByTypeNode(typeNode)),
                .Size = New Size(16, 16)
            }
            Dim image = CType(extension.ProvideValue(Nothing), ImageSource)
            ImageCache.Add(typeNode, image)
            Return image
        End Function
        Public Shared Function GetImagePathByTypeNode(typeNode As TypeNode) As String
            Return "pack://application:,,,/NavigationDemo;component/Images/SolutionExplorer/" & typeNode.ToString() & ".svg"
        End Function
    End Class
End Namespace
