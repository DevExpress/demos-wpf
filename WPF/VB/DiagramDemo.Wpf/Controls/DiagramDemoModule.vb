Imports System
Imports System.IO
Imports System.Windows
Imports System.Windows.Markup
Imports DevExpress.Diagram.Core
Imports DevExpress.Internal
Imports DevExpress.Utils
Imports DevExpress.Xpf.DemoBase
Imports DevExpress.Xpf.Diagram
Imports DevExpress.Xpf.Ribbon
Imports DiagramDemo
Imports System.Runtime.CompilerServices

Namespace DiagramDemo
    Public Class DiagramDemoModule
        Inherits DemoModule
        Protected Overridable ReadOnly Property NeedChangeEditorsTheme As Boolean
            Get
                Return False
            End Get
        End Property
        Protected Overridable Sub LoadDemoData()
        End Sub
        Protected Overrides Function ShowApplicationButton() As Boolean
            Dim designerControl = TryCast(FindName("diagramControl"), DiagramDesignerControl)
            Dim customRibbon = TryCast(FindName("ribbonControl"), RibbonControl)
            Return designerControl IsNot Nothing OrElse customRibbon IsNot Nothing AndAlso customRibbon.ApplicationMenu IsNot Nothing
        End Function
    End Class
    Public Module DiagramControlDemoExtensions
        <Extension()>
        Public Sub LoadDemoData(diagramControl As DiagramControl, dataSourceName As String)
            diagramControl.LoadDocument(GetDataFilePath(dataSourceName))
        End Sub
    End Module
    Public Module DiagramDemoHelper
        Public Function GetDataFilePath(relativePath As String) As String
            Return DataDirectoryHelper.GetFile("Diagram\" & relativePath, DataDirectoryHelper.DataFolderName)
        End Function
        Public Function GetCircleDiagramItemPosition(radius As Double, phase As Double, diagramCenter As Point, itemSize As Size) As Point
            Dim point = GetCartesianPointByPolarPoint(radius, phase)
            Dim offsetX = diagramCenter.X - itemSize.Width / 2R
            Dim offsetY = diagramCenter.Y - itemSize.Height / 2R
            point.Offset(offsetX, offsetY)
            Return point
        End Function
        Public Function GetCartesianPointByPolarPoint(magnitude As Double, phase As Double) As Point
            Dim x = magnitude * Math.Cos(phase)
            Dim y = magnitude * Math.Sin(phase)
            Return New Point(x, y)
        End Function
        Public Sub LayoutCircleDiagramItems(items As DiagramItem(), pageSize As Size, radius As Double)
            Dim phase = -Math.PI / 2R
            Dim phaseDelta = 2 * Math.PI / items.Length
            Dim centerX = pageSize.Width / 2R
            Dim centerY = pageSize.Height / 2R
            Dim center As Point = New Point(centerX, centerY)
            For Each item In items
                item.Position = GetCircleDiagramItemPosition(radius, phase, center, item.DesiredSize)
                phase += phaseDelta
            Next
        End Sub
    End Module
    Public Class DiagramContentItemTool
        Inherits MarkupExtension
        Public Property ToolId As String
        Public Property ToolName As String
        Public Property CustomStyleId As String
        Public Property DefaultSize As Size
        Public Property IsQuick As Boolean

        Public Overrides Function ProvideValue(serviceProvider As IServiceProvider) As Object
            Return New FactoryItemTool(ToolId, Function() ToolName, Function(diagram) CreateItem(), DefaultSize, IsQuick)
        End Function
        Protected Overridable Function CreateItem() As DiagramItem
            Return New DiagramContentItem With {
                .CustomStyleId = CustomStyleId
            }
        End Function
    End Class
End Namespace

Namespace DevExpress.Diagram.Demos
    Public Module DiagramDemoFileHelper
        Public Function GetDataStream(fileName As String) As Stream
            Dim path = GetDataFilePath(fileName)
            Return File.OpenRead(path)
        End Function
        Public Function GetResourceStream(path As String) As Stream
            Dim assembly = GetType(DiagramDemoFileHelper).Assembly
            Return AssemblyHelper.GetResourceStream(assembly, path, True)
        End Function
    End Module
End Namespace
