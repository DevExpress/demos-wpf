Imports System.Windows.Media
Imports DevExpress.IconLibrary
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.DemoBase
Imports DevExpress.Xpf.Grid
Imports DevExpress.Xpf.Grid.TreeList

Namespace NavigationDemo
    <CodeFile("ViewModels/ReportLibraryViewModel.(cs)")>
    Public Partial Class ReportLibraryDemoModule
        Inherits AccordionDemoModule
        Public Sub New()
            InitializeComponent()
        End Sub
    End Class
    Public Class ReportLibraryNodeImageSelector
        Inherits TreeListNodeImageSelector
        Private Shared ReadOnly Folder As ImageSource = DXImageExtension.CreateImageSource("folder_open")
        Private Shared ReadOnly Report As ImageSource = DXImageExtension.CreateImageSource("clipboard_content", palette:=IconPalette.Neutral)
        Public Overrides Function [Select](rowData As TreeListRowData) As ImageSource
            Return If(CType(rowData.Row, ReportLibraryNode).IsFolder, Folder, Report)
        End Function
    End Class
End Namespace
