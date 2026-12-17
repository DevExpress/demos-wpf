Imports DevExpress.Xpf.Map

Namespace MapDemo
    Public Partial Class AzureMapsProvider
        Inherits MapDemoModule
        Private demoValuesProvider As DemoValuesProvider
        Private additionalTilesetLayer As ImageLayer
        Private weatherTilesetLayer As ImageLayer

        Public Sub New()
            InitializeComponent()
            demoValuesProvider = CType(Resources("DemoValuesProvider"), DemoValuesProvider)
            UpdateAdditionalTilesetAppearance()
        End Sub
        Private Function InitMapDataProvider(tileset As AzureTileset) As AzureMapDataProvider
            Return New AzureMapDataProvider() With {
                .Tileset = tileset,
                .AzureKey = demoValuesProvider.DevExpressAzureKey
            }
        End Function
        Private Sub RemoveImageLayer(layer As ImageLayer)
            If layer Is Nothing Then Return
            mapControl.Layers.Remove(layer)
        End Sub
        Private Sub UpdateAdditionalTilesetAppearance()
            If lbAdditionalLayers.EditValue Is Nothing Then
                RemoveImageLayer(additionalTilesetLayer)
                additionalTilesetLayer = Nothing
            Else
                If additionalTilesetLayer Is Nothing Then
                    Dim idx = If(Not chkShowTerrain.IsChecked.Value, 1, 2)
                    additionalTilesetLayer = New ImageLayer()
                    mapControl.Layers.Insert(idx, additionalTilesetLayer)
                End If
                If lbAdditionalLayers.EditValue.Equals("Hybrid Road") Then
                    If lbAppearance.EditValue.Equals("Light") Then
                        additionalTilesetLayer.DataProvider = InitMapDataProvider(AzureTileset.BaseHybridRoad)
                    Else
                        additionalTilesetLayer.DataProvider = InitMapDataProvider(AzureTileset.BaseHybridDarkgrey)
                    End If
                ElseIf lbAdditionalLayers.EditValue.Equals("Labels") Then
                    If lbAppearance.EditValue.Equals("Light") Then
                        additionalTilesetLayer.DataProvider = InitMapDataProvider(AzureTileset.BaseLabelsRoad)
                    Else
                        additionalTilesetLayer.DataProvider = InitMapDataProvider(AzureTileset.BaseLabelsDarkgrey)
                    End If
                End If
            End If
        End Sub
        Private Sub UpdateRoadTilesetAppearance()
            RemoveImageLayer(additionalTilesetLayer)
            additionalTilesetLayer = Nothing
            If lbAppearance.EditValue.Equals("Light") Then
                baseTilesetLayer.DataProvider = InitMapDataProvider(AzureTileset.BaseRoad)
            Else
                baseTilesetLayer.DataProvider = InitMapDataProvider(AzureTileset.BaseDarkGrey)
            End If
        End Sub
        Private Sub lbMapStyle_EditValueChanged(sender As Object, e As DevExpress.Xpf.Editors.EditValueChangedEventArgs)
            If lbMapStyle.EditValue.Equals("Satellite") Then
                baseTilesetLayer.DataProvider = InitMapDataProvider(AzureTileset.Imagery)
                UpdateAdditionalTilesetAppearance()
            Else
                UpdateRoadTilesetAppearance()
            End If
        End Sub
        Private Sub chkShowTerrain_EditValueChanged(sender As Object, e As System.Windows.RoutedEventArgs)
            If chkShowTerrain.IsChecked.Value Then
                Dim imageLayer As ImageLayer = New ImageLayer() With {
                    .DataProvider = InitMapDataProvider(AzureTileset.TerraMain)
                }
                mapControl.Layers.Insert(1, imageLayer)
            Else
                mapControl.Layers.RemoveAt(1)
            End If
        End Sub
        Private Sub lbAppearance_EditValueChanged(sender As Object, e As DevExpress.Xpf.Editors.EditValueChangedEventArgs)
            If lbMapStyle.EditValue.Equals("Satellite") Then
                UpdateAdditionalTilesetAppearance()
            Else
                UpdateRoadTilesetAppearance()
            End If
        End Sub
        Private Sub lbAdditionalLayers_EditValueChanged(sender As Object, e As DevExpress.Xpf.Editors.EditValueChangedEventArgs)
            UpdateAdditionalTilesetAppearance()
        End Sub
        Private Sub lbWeather_EditValueChanged(sender As Object, e As DevExpress.Xpf.Editors.EditValueChangedEventArgs)
            If lbWeather.EditValue Is Nothing Then
                RemoveImageLayer(weatherTilesetLayer)
                weatherTilesetLayer = Nothing
            Else
                If weatherTilesetLayer Is Nothing Then
                    Dim idx = If(Not chkShowTerrain.IsChecked.Value, 1, 2)
                    If additionalTilesetLayer IsNot Nothing Then idx += 1
                    weatherTilesetLayer = New ImageLayer()
                    mapControl.Layers.Insert(idx, weatherTilesetLayer)
                End If
                If lbWeather.EditValue.Equals("Radar") Then
                    weatherTilesetLayer.DataProvider = InitMapDataProvider(AzureTileset.WeatherRadarMain)
                Else
                    weatherTilesetLayer.DataProvider = InitMapDataProvider(AzureTileset.WeatherInfraredMain)
                End If
            End If
        End Sub
    End Class
End Namespace
