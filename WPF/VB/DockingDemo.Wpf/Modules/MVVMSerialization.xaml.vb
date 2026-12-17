Imports DevExpress.Xpf.DemoBase
Imports DevExpress.Xpf.Docking

Namespace DockingDemo
    <CodeFile("ViewModels/SerializationViewModel.(cs)")>
    Public Partial Class MVVMSerialization
        Inherits DockingDemoModule
        Public Sub New()
            InitializeComponent()
        End Sub
    End Class
    Public Class MVVMSerializationLayoutAdapter
        Implements ILayoutAdapter
#Region "ILayoutAdapter Members"
        Private Function Resolve(owner As DockLayoutManager, item As Object) As String Implements ILayoutAdapter.Resolve
            Dim panelHost = owner.GetItem("PanelHost")
            If panelHost Is Nothing Then
                panelHost = New LayoutGroup() With {
                    .Name = "PanelHost",
                    .DestroyOnClosingChildren = False
                }
                owner.LayoutRoot.Add(panelHost)
            End If
            Return "PanelHost"
        End Function
#End Region
    End Class
End Namespace
