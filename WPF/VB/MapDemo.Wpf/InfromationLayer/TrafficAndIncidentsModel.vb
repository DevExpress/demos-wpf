Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Windows.Media.Effects
Imports System.Windows.Threading
Imports DevExpress.Map
Imports DevExpress.Mvvm
Imports DevExpress.Mvvm.DataAnnotations
Imports DevExpress.Xpf.Map

Namespace MapDemo
    <POCOViewModel>
    Public Class TrafficAndIncidentsModel
        Inherits ViewModelBase
        Private ReadOnly mainModule As TrafficAndIncidents
        Private ReadOnly itemsField As ObservableCollection(Of MapItem)
        Private ReadOnly waypointsField As ObservableCollection(Of RouteWaypoint)
        Private ReadOnly trafficIncidentTimer As DispatcherTimer = New DispatcherTimer()
        Private ReadOnly routePropertiesTimer As DispatcherTimer = New DispatcherTimer()
        Private viewport As MapBounds
        Private requestErrorMessageField As String

        Public ReadOnly Property Items As ObservableCollection(Of MapItem)
            Get
                Return itemsField
            End Get
        End Property
        Public ReadOnly Property Waypoints As ObservableCollection(Of MapItem)
            Get
                Return itemsField
            End Get
        End Property
        Public Property MapCenterPoint As CoordPoint
        Public ReadOnly Property RequestErrorMessage As String
            Get
                Return requestErrorMessageField
            End Get
        End Property
        Public ReadOnly Property RequestErrorMessageVisible As Boolean
            Get
                Return Not Equals(requestErrorMessageField, Nothing)
            End Get
        End Property

        Public Sub New([module] As TrafficAndIncidents)
            mainModule = [module]
            MapCenterPoint = New GeoPoint(38.90507, -77.01909)
            itemsField = New ObservableCollection(Of MapItem)()
            waypointsField = New ObservableCollection(Of RouteWaypoint)()

            AddWaypoint("A", New GeoPoint(39.025538, -77.203833))
            AddWaypoint("B", New GeoPoint(38.960899, -76.98296))
            AddWaypoint("C", New GeoPoint(38.905435, -77.127861))
            AddWaypoint("D", New GeoPoint(38.8501856, -76.9276787))

            trafficIncidentTimer.Interval = TimeSpan.FromSeconds(2.5)
            AddHandler trafficIncidentTimer.Tick, Sub(s, e) SendTrafficIncidentsRequest()
            routePropertiesTimer.Interval = TimeSpan.FromSeconds(0.5)
            AddHandler routePropertiesTimer.Tick, Sub(s, e) SendRouteRequest()
        End Sub
        Private Sub SendTrafficIncidentsRequest()
            trafficIncidentTimer.Stop()
            mainModule.IncidentLayer.ClearResults()
            Dim boundingBox As SearchBoundingBox = New SearchBoundingBox() With {
                .WestLongitude = viewport.Left,
                .NorthLatitude = viewport.Top,
                .EastLongitude = viewport.Right,
                .SouthLatitude = viewport.Bottom
            }
            Dim options As AzureTrafficIncidentOptions = New AzureTrafficIncidentOptions()
            mainModule.IncidentDataProvider.RequestTrafficIncidents(boundingBox, CInt(mainModule.mapControl.ZoomLevel), -1, options)
        End Sub

        Public Sub AddWaypoint(description As String, location As GeoPoint)
            If waypointsField.Count = 4 Then waypointsField.Clear()
            Dim pinLetter = Convert.ToChar(Convert.ToInt32("A"c) + waypointsField.Count)
            Dim name As String = New String(pinLetter, 1)
            waypointsField.Add(New RouteWaypoint(description, location))
            Items.Add(New MapPushpin() With {
                .Location = location,
                .Information = description,
                .TraceDepth = 0,
                .Text = name
            })
            SendRouteRequest()
        End Sub
        Public Sub ProcessRouteItems(items As MapItem())
            Dim pushpinIndex = 0
            For Each item In items
                Dim pushpin As MapPushpin = TryCast(item, MapPushpin)
                If pushpin IsNot Nothing Then
                    Dim pinLetter = Convert.ToChar(Convert.ToInt32("A"c) + Math.Min(Threading.Interlocked.Increment(pushpinIndex), pushpinIndex - 1))
                    pushpin.Text = New String(pinLetter, 1)
                End If
                Dim polyline As MapPolyline = TryCast(item, MapPolyline)
                If polyline IsNot Nothing Then polyline.Effect = New DropShadowEffect() With {
.Direction = -90,
.ShadowDepth = 1
}
            Next
            Me.Items.Clear()
        End Sub
        Public Sub UpdateViewport(newViewport As MapBounds)
            viewport = newViewport
            trafficIncidentTimer.Stop()
            trafficIncidentTimer.Start()
        End Sub
        Public Sub UpdateRoute()
            requestErrorMessageField = Nothing
            RaisePropertyChanged(NameOf(TrafficAndIncidentsModel.RequestErrorMessage))
            RaisePropertyChanged(NameOf(TrafficAndIncidentsModel.RequestErrorMessageVisible))
            routePropertiesTimer.Stop()
            routePropertiesTimer.Start()
        End Sub
        Public Sub UpdateErrorMessage(exception As Exception)
            Dim message = exception.Message
            Const startPattern = """message"":"""
            Dim startIndex = message.IndexOf(startPattern)
            If startIndex < 0 Then Return
            message = message.Substring(startIndex + startPattern.Length)
            message = message.Substring(0, message.IndexOf(""""))
            requestErrorMessageField = message
            RaisePropertyChanged(NameOf(TrafficAndIncidentsModel.RequestErrorMessage))
            RaisePropertyChanged(NameOf(TrafficAndIncidentsModel.RequestErrorMessageVisible))
        End Sub
        Public Sub SendRouteRequest()
            routePropertiesTimer.Stop()
            If waypointsField.Count = 4 Then
                Dim options As AzureRouteOptions = New AzureRouteOptions() With {
                    .TravelMode = mainModule.travelModeRadioGroup.EditValue,
                    .AvoidTypes = ConvertListObjectToEnumFlags(mainModule.avoidTypesComboBox.EditValue),
                    .SectionTypes = ConvertListObjectToEnumFlags(mainModule.sectionTypesComboBox.EditValue),
                    .MaxAlternatives = mainModule.maxAlternativesSpinEdit.Value,
                    .OptimizeWaypoints = mainModule.optimizeWaypointsCheckBox.EditValue
                }
                mainModule.RouteDataProvider.CalculateRoute(New List(Of RouteWaypoint)(waypointsField), options)
            End If
        End Sub
    End Class
End Namespace
