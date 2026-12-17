Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Globalization
Imports System.Linq
Imports System.Windows.Data
Imports System.Windows.Media
Imports DevExpress.Map
Imports DevExpress.Mvvm
Imports DevExpress.Mvvm.POCO
Imports DevExpress.Xpf.Charts.Sankey
Imports DevExpress.Xpf.Map

Namespace SankeyDemo
    Public Class InteractionViewModel
        Inherits BindableBase
        Public Shared Function Create() As InteractionViewModel
            Return ViewModelSource.Create(Function() New InteractionViewModel())
        End Function

        Private ReadOnly data As List(Of Export)
        Private continentColorPairsField As Dictionary(Of String, Color) = New Dictionary(Of String, Color)()
        Private continentCountriesPairs As Dictionary(Of String, List(Of String))

        Private countryNameExportPairs As Dictionary(Of String, List(Of Export)) = New Dictionary(Of String, List(Of Export))()
        Private countryNameMapItemPairs As Dictionary(Of String, MapItem) = New Dictionary(Of String, MapItem)()
        Private exportMapArrowPairs As Dictionary(Of Export, MapPolyline) = New Dictionary(Of Export, MapPolyline)()

        Private highlightedSankeyItemsField As ObservableCollection(Of Object) = New ObservableCollection(Of Object)()
        Private selectedExportItemsField As ObservableCollection(Of Object) = New ObservableCollection(Of Object)()
        Private selectedMapItemsField As ObservableCollection(Of MapItem) = New ObservableCollection(Of MapItem)()
        Private updateSelectedArrows As Boolean = True

        Public Overridable Property MapArrowStorage As MapItemStorage
        Public Overridable Property DataAdapter As ShapefileDataAdapter
        Public Overridable Property ContinentColorPairs As Dictionary(Of String, Color)
            Get
                Return continentColorPairsField
            End Get
            Set(value As Dictionary(Of String, Color))
                continentColorPairsField = value
            End Set
        End Property
        Public Overridable ReadOnly Property SankeyData As List(Of Export)
            Get
                Return data
            End Get
        End Property
        Public Overridable Property Colorizer As SankeyColorizerBase
        Public Overridable ReadOnly Property SelectedMapItems As IList
            Get
                Return selectedMapItemsField
            End Get

        End Property
        Public Overridable ReadOnly Property HighlightedSankeyItems As IList
            Get
                Return highlightedSankeyItemsField
            End Get
        End Property
        Public Overridable ReadOnly Property SelectedExportItems As IList
            Get
                Return selectedExportItemsField
            End Get
        End Property
        Public Overridable Property MapFileUri As Uri

        Protected Sub New()
            AddHandler highlightedSankeyItemsField.CollectionChanged, Sub(sender, eventArgs) ShowArrowsByHighlightedItems(highlightedSankeyItemsField)
            AddHandler selectedExportItemsField.CollectionChanged, Sub(sender, eventArgs) ShowArrowsBySelectedItems(selectedExportItemsField)
            AddHandler selectedMapItemsField.CollectionChanged, Sub(sender, eventArgs) ShowArrowsBySelectedMapItems(selectedMapItemsField)
            MapArrowStorage = New MapItemStorage()
            DataAdapter = New ShapefileDataAdapter()
            data = OilTradeDataGenerator.GetData()
            AddHandler DataAdapter.ShapesLoaded, AddressOf DataAdapter_ShapesLoaded
            MapFileUri = GetFileUri("Countries.shp")
            DataAdapter.FileUri = MapFileUri
            continentColorPairsField = GetContinentColorPairs_InteractionDemo()
            continentCountriesPairs = GetContinentCountriesPairs_InteractionDemo()
            Colorizer = New ContinentColorizer() With {
                .ContinentCountriesPairs = continentCountriesPairs,
                .ContinentColorPairs = continentColorPairsField
            }
        End Sub

        Private Sub DataAdapter_ShapesLoaded(sender As Object, e As ShapesLoadedEventArgs)
            Dim territoryNameBorderCoordPairs = GetTerritoryCenterPoints(e.Shapes)
            CreateArrows(territoryNameBorderCoordPairs)
            DisableUnknownItems(e.Shapes)
        End Sub
        Private Sub DisableUnknownItems(mapItems As IList(Of MapItem))
            For Each mapItem In mapItems
                Dim countryName As String = mapItem.Attributes("NAME").Value.ToString()
                If countryNameExportPairs.ContainsKey(countryName) Then Continue For
                countryName = mapItem.Attributes("CONTINENT").Value.ToString()
                If Not countryNameExportPairs.ContainsKey(countryName) Then mapItem.Visible = False
            Next
        End Sub
        Private Function GetTerritoryCenterPoints(mapItems As IList(Of MapItem)) As Dictionary(Of String, List(Of CoordPoint))
            Dim territoryNameCenterCoordPairs = New Dictionary(Of String, List(Of CoordPoint))()
            Dim nodeNames As List(Of String) = data.[Select](Function(export) export.Exporter).Union(data.[Select](Function(export) export.Importer)).ToList()
            For Each mapItem In mapItems
                Dim countryName As String = mapItem.Attributes("NAME").Value.ToString()
                If Not nodeNames.Contains(countryName) Then countryName = mapItem.Attributes("CONTINENT").Value.ToString()
#If NET
                countryNameMapItemPairs.TryAdd(countryName, mapItem)
#Else
                if(!countryNameMapItemPairs.ContainsKey(countryName))
                    countryNameMapItemPairs.Add(countryName, mapItem);
#End If

                Dim buffPoints As List(Of CoordPoint) = Nothing
                If Not territoryNameCenterCoordPairs.TryGetValue(countryName, buffPoints) Then
                    buffPoints = New List(Of CoordPoint)()
                    territoryNameCenterCoordPairs.Add(countryName, buffPoints)
                End If
                For Each figure In CType(CType(mapItem, MapPath).Data, MapPathGeometry).Figures
                    For Each segment As MapPolyLineSegment In figure.Segments
                        buffPoints.AddRange(segment.Points)
                    Next
                Next
            Next
            Return territoryNameCenterCoordPairs
        End Function
        Private Sub CreateArrows(territoryNameBorderCoordPairs As Dictionary(Of String, List(Of CoordPoint)))
            exportMapArrowPairs = New Dictionary(Of Export, MapPolyline)()
            For Each export In data
                Dim startPoint = GetAveragePoint(territoryNameBorderCoordPairs(export.Exporter))
                Dim endPoint = GetAveragePoint(territoryNameBorderCoordPairs(export.Importer))

                Dim polyline = New MapPolyline()
                polyline.Points.Add(startPoint)
                polyline.Points.Add(endPoint)
                SetPolylineDrawOptions(polyline)
                MapArrowStorage.Items.Add(polyline)

                If Not countryNameExportPairs.ContainsKey(export.Exporter) Then countryNameExportPairs.Add(export.Exporter, New List(Of Export)())
                countryNameExportPairs(export.Exporter).Add(export)
                exportMapArrowPairs.Add(export, polyline)
            Next
        End Sub
        Private Sub SetPolylineDrawOptions(shape As MapPolyline)
            shape.IsGeodesic = True
            shape.EndLineCap = New MapLineCap() With {
                .Visible = True
            }
            SetShapeDrawOptions(shape)
        End Sub
        Private Sub SetShapeDrawOptions(shape As MapShape)
            shape.Fill = New SolidColorBrush(Color.FromRgb(209, 28, 28))
            shape.Stroke = New SolidColorBrush(Color.FromRgb(209, 28, 28))
            shape.StrokeStyle = New StrokeStyle() With {
                .Thickness = 1.5
            }
            shape.Visible = False
        End Sub
        Private Function GetAveragePoint(points As List(Of CoordPoint)) As GeoPoint
            Dim longitudeSum As Double = 0, latitudeSum As Double = 0
            For Each point As GeoPoint In points
                longitudeSum += point.Longitude
                latitudeSum += point.Latitude
            Next
            Return New GeoPoint(latitudeSum / points.Count, longitudeSum / points.Count)
        End Function

        Private Sub ShowArrowsByHighlightedItems(activeItems As ObservableCollection(Of Object))
            HideAllUnselectedArrows()
            If activeItems Is Nothing OrElse activeItems.Count = 0 Then Return
            Dim linkTags = New List(Of Export)()
            For Each tag In activeItems
                If TypeOf tag Is Export Then linkTags.Add(CType(tag, Export))
            Next

            SetArrowVisibilityByExport(linkTags, True)
        End Sub
        Private Sub ShowArrowsBySelectedItems(selectedItems As ObservableCollection(Of Object))
            If Not updateSelectedArrows Then Return
            updateSelectedArrows = False
            selectedMapItemsField.Clear()
            Dim linkTags = New List(Of Export)()
            For Each tag In selectedItems
                If TypeOf tag Is Export Then linkTags.Add(CType(tag, Export))
            Next
            For Each export As Export In linkTags
                Dim mapItem = countryNameMapItemPairs(export.Exporter)
                If Not selectedMapItemsField.Contains(mapItem) Then selectedMapItemsField.Add(mapItem)
                mapItem = countryNameMapItemPairs(export.Importer)
                If Not selectedMapItemsField.Contains(mapItem) Then selectedMapItemsField.Add(mapItem)
            Next
            updateSelectedArrows = True

            SetArrowVisibilityByExport(linkTags, True)
            HideAllUnselectedArrows()
        End Sub
        Private Sub ShowArrowsBySelectedMapItems(selectedMapItems As ObservableCollection(Of MapItem))
            If Not updateSelectedArrows Then Return

            updateSelectedArrows = False
            selectedExportItemsField.Clear()
            For Each mapItem As MapItem In selectedMapItems
                Dim countryName As String = mapItem.Attributes("NAME").Value.ToString()
                If Not countryNameExportPairs.ContainsKey(countryName) Then countryName = mapItem.Attributes("CONTINENT").Value.ToString()
                If Not countryNameExportPairs.ContainsKey(countryName) Then Continue For
                For Each export In countryNameExportPairs(countryName)
                    selectedExportItemsField.Add(export)
                Next
                SetArrowVisibilityByExport(countryNameExportPairs(countryName), True)
            Next
            updateSelectedArrows = True

            HideAllUnselectedArrows()
        End Sub
        Private Sub HideAllUnselectedArrows()
            For Each linkTagMapArrowPair In exportMapArrowPairs
                If selectedExportItemsField Is Nothing OrElse Not selectedExportItemsField.Contains(linkTagMapArrowPair.Key) Then linkTagMapArrowPair.Value.Visible = False
            Next
        End Sub
        Private Sub SetArrowVisibilityByExport(items As IEnumerable(Of Export), visible As Boolean)
            For Each link In items
                exportMapArrowPairs(link).Visible = visible
            Next
        End Sub
    End Class

    Public Class ColorValueDictionaryToColorCollectionConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Dim continentColorPairs = CType(value, Dictionary(Of String, Color))
            Dim colorCollection = New ColorCollection()
            For Each color In continentColorPairs.Values
                colorCollection.Add(color)
            Next
            Return colorCollection
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Return Nothing
        End Function
    End Class

    Public Class StringKeyDictionaryToColorizerKeyItemCollectionConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Dim continentColorPairs = CType(value, Dictionary(Of String, Color))
            Dim keyItemCollection = New ColorizerKeyItemCollection()
            For Each key In continentColorPairs.Keys
                keyItemCollection.Add(New ColorizerKeyItem() With {
                    .Key = key,
                    .Name = key
                })
            Next
            Return keyItemCollection
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Return Nothing
        End Function
    End Class

    Public Class InteractionDemoToolTipConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Dim text = ""
            Dim totalImportAndExportText = ""
            If TypeOf value Is SankeyNode Then
                Dim node = CType(value, SankeyNode)
                If node.InputLinks IsNot Nothing AndAlso node.InputLinks.Count > 0 Then
                    totalImportAndExportText += "Total import: " & Enumerable.Select(Of SankeyLink, Global.System.[Double])(node.InputLinks, CType(Function(link) link.TotalWeight, Func(Of SankeyLink, Double))).Sum().ToString() & " million tonnes" & Environment.NewLine
                    text += "Import:" & Environment.NewLine
                    For Each inputLink In node.InputLinks
                        text += inputLink.TotalWeight.ToString() & " million tonnes from " & inputLink.SourceNode.Tag.ToString() & Environment.NewLine
                    Next
                End If
                If node.OutputLinks IsNot Nothing AndAlso node.OutputLinks.Count > 0 Then
                    If Not String.IsNullOrEmpty(text) Then text += Environment.NewLine
                    totalImportAndExportText += "Total export: " & Enumerable.Select(Of SankeyLink, Global.System.[Double])(node.OutputLinks, CType(Function(link) link.TotalWeight, Func(Of SankeyLink, Double))).Sum().ToString() & " million tonnes" & Environment.NewLine
                    text += "Export:" & Environment.NewLine
                    For Each outputLink In node.OutputLinks
                        text += outputLink.TotalWeight.ToString() & " million tonnes to " & outputLink.TargetNode.Tag.ToString() & Environment.NewLine
                    Next
                End If
                text = text.Remove(text.Length - Environment.NewLine.Length, Environment.NewLine.Length)
                If Not String.IsNullOrEmpty(totalImportAndExportText) Then totalImportAndExportText += Environment.NewLine
            ElseIf TypeOf value Is SankeyLink Then
                Dim link = CType(value, SankeyLink)
                text = String.Format("${0} million tonnes", link.TotalWeight)
            End If
            Return totalImportAndExportText & text
        End Function
        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
End Namespace
