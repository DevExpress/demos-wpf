Imports System.IO
Imports DevExpress.Mvvm.UI
Imports DevExpress.Xpf.Core.Serialization

Namespace DockingDemo
    Public Interface IDockLayoutManagerSerializationService
        Sub Serialize(path As String)
        Sub Serialize(stream As Stream)
        Sub Deserialize(path As String)
        Sub Deserialize(stream As Stream)
    End Interface
    Public Class DockLayoutManagerSerializationService
        Inherits ServiceBase
        Implements IDockLayoutManagerSerializationService
        Private Sub Deserialize1(path As String) Implements IDockLayoutManagerSerializationService.Deserialize
            Call DXSerializer.Deserialize(AssociatedObject, path, AssociatedObject.GetType().Name, Nothing)
        End Sub
        Private Sub Deserialize2(stream As Stream) Implements IDockLayoutManagerSerializationService.Deserialize
            Call DXSerializer.Deserialize(AssociatedObject, stream, AssociatedObject.GetType().Name, Nothing)
        End Sub
        Private Sub Serialize1(path As String) Implements IDockLayoutManagerSerializationService.Serialize
            Call DXSerializer.Serialize(AssociatedObject, path, AssociatedObject.GetType().Name, Nothing)
        End Sub
        Private Sub Serialize2(stream As Stream) Implements IDockLayoutManagerSerializationService.Serialize
            Call DXSerializer.Serialize(AssociatedObject, stream, AssociatedObject.GetType().Name, Nothing)
        End Sub
    End Class
End Namespace
