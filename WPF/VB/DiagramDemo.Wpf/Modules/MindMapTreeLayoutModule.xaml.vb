Imports System.Windows
Imports DevExpress.Diagram.Core
Imports DevExpress.Diagram.Demos
Imports DevExpress.Xpf.Diagram

Namespace DiagramDemo
    Public Partial Class MindMapTreeLayoutModule
        Inherits LayoutModuleBase
        Protected Overrides ReadOnly Property Diagram As DiagramControl
            Get
                Return diagramControl
            End Get
        End Property

        Public Sub New()
            InitializeComponent()
            MainWindow.InitCommonRibbon(diagramControl)
            diagramControl.LoadDemoData("MindMapTreeLayoutDiagram.xml")
        End Sub
        Protected Overrides Sub RelayoutDiagramCore()
            diagramControl.ApplyMindMapTreeLayout()
        End Sub
        Private Sub CreateChild(sender As Object, e As RoutedEventArgs)
            Dim parent = TryCast(diagramControl.PrimarySelection, DiagramItem)
            Dim size = GetSize(GetItemLevel(parent) + 1)
            Dim child = New DiagramShape() With {
                .Shape = BasicShapes.Ellipse,
                .Width = size.Width,
                .Height = size.Height,
                .FontSize = GetFontSize(GetItemLevel(parent) + 1),
                .Content = "New Item"
            }
            child.ThemeStyleId = GetMindMapStyle(child, parent)
            diagramControl.Items.Add(child)
            diagramControl.Items.Add(New DiagramConnector() With {
                .Type = ConnectorType.Curved,
                .ThemeStyleId = child.ThemeStyleId,
                .StrokeThickness = 3,
                .BeginItem = parent,
                .EndItem = child
            })
            RelayoutDiagramCore()
        End Sub
    End Class
End Namespace
