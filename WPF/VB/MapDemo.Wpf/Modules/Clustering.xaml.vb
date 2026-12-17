Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Windows
Imports System.Windows.Input
Imports System.Windows.Threading
Imports DevExpress.Mvvm.DataAnnotations
Imports DevExpress.Mvvm.POCO
Imports DevExpress.Xpf.Map

Namespace MapDemo

    Public Partial Class Clustering
        Inherits MapDemoModule
        Private viewModel As ClusteringViewModel

        Public Sub New()
            InitializeComponent()
            viewModel = ViewModelSource.Create(Function() New ClusteringViewModel(TryCast(FindResource("clusterTemplate"), DataTemplate)))
            DataContext = viewModel
        End Sub

        Private Sub Map_MouseUp(sender As Object, e As MouseButtonEventArgs)
            Dim objects = Map.CalcHitInfo(e.GetPosition(Map)).HitObjects
            If objects.Length > 0 Then Map.ZoomToFit(CType(objects(0), MapItem).ClusteredItems)
        End Sub
        Private Sub MapDemoModule_ModuleLoaded(sender As Object, e As RoutedEventArgs)
            viewModel.IsLoaded = True
        End Sub
    End Class

    <POCOViewModel>
    Public Class ClusteringViewModel
        Private Shared ReadOnly AttributeName As String = "location"
        Private ReadOnly clusterersField As IList(Of ClustererInfo) = New ObservableCollection(Of ClustererInfo) From {
            ViewModelSource.Create(Function() New ClustererInfo() With {
                .Name = "Marker clusterer",
                .Clusterer = New MarkerClusterer()
            }),
            ViewModelSource.Create(Function() New ClustererInfo() With {
                .Name = "Distance-based clusterer",
                .Clusterer = New DistanceBasedClusterer()
            })
        }

        Private clusterTemplate As DataTemplate
        Private customSettingsField As MapCustomElementSettings
        Private groupProviderField As AttributeGroupProvider

        Private ReadOnly Property Clusterer As MapClusterer
            Get
                Return If(ClustererInfo IsNot Nothing, ClustererInfo.Clusterer, Nothing)
            End Get
        End Property
        Private ReadOnly Property CustomSettings As MapCustomElementSettings
            Get
                If customSettingsField Is Nothing Then customSettingsField = New MapCustomElementSettings() With {
.ContentTemplate = clusterTemplate
}
                Return customSettingsField
            End Get
        End Property
        Private ReadOnly Property GroupProvider As AttributeGroupProvider
            Get
                If groupProviderField Is Nothing Then groupProviderField = New AttributeGroupProvider() With {
.AttributeName = AttributeName
}
                Return groupProviderField
            End Get
        End Property

        Public Sub New(clusterTemplate As DataTemplate)
            ClustererInfo = clusterersField(0)
            StepInPixels = 50
            Me.clusterTemplate = clusterTemplate
            UsingCustomTemplate = True
        End Sub

        Public Overridable ReadOnly Property Clusterers As IList(Of ClustererInfo)
            Get
                Return clusterersField
            End Get
        End Property
        Public Overridable Property ClustererInfo As ClustererInfo
        Public Overridable Property StepInPixels As Double
        Public Overridable Property AttributeClusteringEnabled As Boolean
        Public Overridable Property IsClustering As Boolean
        Public Overridable Property IsLoaded As Boolean
        Public Overridable Property UsingCustomTemplate As Boolean
        Public Overridable Property LegendHeaderText As String
        Public Overridable Property DataContext As Object

        Protected Sub OnStepInPixelsChanged()
            If Clusterer IsNot Nothing Then Clusterer.StepInPixels = CInt(StepInPixels)
        End Sub
        Protected Sub OnClustererInfoChanged()
            Update()
        End Sub
        Protected Sub OnClustererInfoChanging()
            If Clusterer IsNot Nothing Then UnsubscribeEvents()
        End Sub
        Protected Sub OnAttributeClusteringEnabledChanged()
            Update()
        End Sub
        Protected Sub OnUsingCustomTemplateChanged()
            Update()
        End Sub

        Private Sub SubscribeEvents()
            AddHandler Clusterer.Clustered, AddressOf OnClustered
            AddHandler Clusterer.Clustering, AddressOf OnClustering
        End Sub
        Private Sub UnsubscribeEvents()
            RemoveHandler Clusterer.Clustered, AddressOf OnClustered
            RemoveHandler Clusterer.Clustering, AddressOf OnClustering
        End Sub
        Private Sub OnClustering(sender As Object, e As EventArgs)
            IsClustering = True
        End Sub
        Private Sub OnClustered(sender As Object, e As ClusteredEventArgs)
            Call Dispatcher.CurrentDispatcher.BeginInvoke(New Action(Sub() IsClustering = False), DispatcherPriority.Render, Nothing)
        End Sub
        Private Sub Update()
            If Clusterer Is Nothing Then Return
            SubscribeEvents()
            Clusterer.GroupProvider = If(AttributeClusteringEnabled, GroupProvider, Nothing)
            Clusterer.ClusterSettings = If(UsingCustomTemplate, CustomSettings, Nothing)
            LegendHeaderText = If(AttributeClusteringEnabled, "Tree location", "Tree density")
        End Sub
    End Class

    <POCOViewModel>
    Public Class ClustererInfo
        Public Overridable Property Name As String
        Public Overridable Property Clusterer As MapClusterer
    End Class
End Namespace
