Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.IO
Imports System.Xml.Serialization
Imports DevExpress.Mvvm
Imports DevExpress.Mvvm.POCO
Imports DevExpress.Utils
Imports DevExpress.Xpf.DemoBase.Helpers

Namespace DockingDemo.ViewModels
    Public Class SerializableViewModel
        Protected Sub New()
        End Sub

        Public Property Content As Object
        Public Property DisplayName As String
        Public Property Name As String

        Public Shared Function Create() As SerializableViewModel
            Return ViewModelSource.Create(Function() New SerializableViewModel())
        End Function
        Public Shared Function Create(id As Integer) As SerializableViewModel
            Dim vm = ViewModelSource.Create(Function() New SerializableViewModel())
            vm.Name = "Model" & id.ToString()
            vm.DisplayName = "Model " & id.ToString()
            vm.Content = id
            Return vm
        End Function
        Public Shared Function Create(info As SerializationInfo) As SerializableViewModel
            Dim vm = Create()
            vm.ApplySerializationInfo(info)
            Return vm
        End Function
        Public Function GetSerializationInfo() As SerializationInfo
            Return New SerializationInfo() With {
                .Content = Content,
                .DisplayName = DisplayName,
                .Name = Name
            }
        End Function
        Private Sub ApplySerializationInfo(info As SerializationInfo)
            Content = info.Content
            DisplayName = info.DisplayName
            Name = info.Name
        End Sub

        Public Class SerializationInfo
            Public Sub New()
            End Sub

            Public Property Content As Object
            Public Property DisplayName As String
            Public Property Name As String
        End Class
    End Class
    Public Class MVVMSerializationViewModel
        Inherits ViewModelBase
        Private _Items As IList(Of Object)
        Private layoutStream As Stream
        Private vmStream As Stream

        Public Sub New()
            _Items = GenerateItems(5)
        End Sub

        Public ReadOnly Property Items As IList(Of Object)
            Get
                Return _Items
            End Get
        End Property
        Public Overridable ReadOnly Property SerializationService As IDockLayoutManagerSerializationService
            Get
                Return Nothing
            End Get
        End Property

        Public Function CanRestore() As Boolean
            Return vmStream IsNot Nothing AndAlso layoutStream IsNot Nothing
        End Function
        Public Sub Restore()
            vmStream.Position = 0
            layoutStream.Position = 0
            RestoreFromStream(vmStream)
            SerializationService.Deserialize(layoutStream)
        End Sub
        Public Sub RestoreSample(index As Integer)
            Dim assembly = Reflection.Assembly.GetExecutingAssembly()
            Dim vmName = String.Format("views{0}.xml", index + 1)
            Using resourceStream = AssemblyHelper.GetEmbeddedResourceStream(assembly, DemoHelper.GetPath("Layouts/MVVMSerialization/", assembly) & vmName, True)
                RestoreFromStream(resourceStream)
            End Using
            Dim name = String.Format("savedworkspace{0}.xml", index + 1)
            Using resourceStream = AssemblyHelper.GetEmbeddedResourceStream(assembly, DemoHelper.GetPath("Layouts/MVVMSerialization/", assembly) & name, True)
                SerializationService.Deserialize(resourceStream)
            End Using
        End Sub
        Public Sub Store()
            If vmStream Is Nothing Then vmStream = New MemoryStream()
            If layoutStream Is Nothing Then layoutStream = New MemoryStream()
            vmStream.SetLength(0)
            layoutStream.SetLength(0)
            StoreToStream(vmStream)
            SerializationService.Serialize(layoutStream)
        End Sub
        Private Function GenerateItems(count As Integer) As IList(Of Object)
            Dim items As ObservableCollection(Of Object) = New ObservableCollection(Of Object)()
            For i = 0 To count - 1
                items.Add(SerializableViewModel.Create(i))
            Next
            Return items
        End Function
        Private Sub RestoreFromStream(stream As Stream)
            Dim serializer = ViewModelSerializer.Deserialize(stream)
            Items.Clear()
            For Each info In serializer.Infos
                Items.Add(SerializableViewModel.Create(info))
            Next
        End Sub
        Private Sub StoreToStream(stream As Stream)
            Dim serializer As ViewModelSerializer = New ViewModelSerializer()
            For Each item As SerializableViewModel In Items
                serializer.Infos.Add(item.GetSerializationInfo())
            Next
            ViewModelSerializer.Serialize(stream, serializer)
        End Sub

        <XmlRoot("ViewModels")>
        Public Class ViewModelSerializer
            Public Sub New()
                Infos = New List(Of SerializableViewModel.SerializationInfo)()
            End Sub

            Public Property Infos As List(Of SerializableViewModel.SerializationInfo)
            Public Property Name As String

            Public Shared Function Deserialize(stream As Stream) As ViewModelSerializer
                Return SafeXml.Deserialize(Of ViewModelSerializer)(stream, New Type() {GetType(SerializableViewModel.SerializationInfo)})
            End Function
            Public Shared Sub Serialize(stream As Stream, obj As ViewModelSerializer)
                SafeXml.Serialize(Of ViewModelSerializer)(stream, obj, New Type() {GetType(SerializableViewModel.SerializationInfo)})
            End Sub
            Public Shared Sub Serialize(path As String, obj As ViewModelSerializer)
                Using st As Stream = New FileStream(path, FileMode.Create)
                    SafeXml.Serialize(Of ViewModelSerializer)(st, obj, New Type() {GetType(SerializableViewModel.SerializationInfo)})
                End Using
            End Sub
        End Class
    End Class
End Namespace
