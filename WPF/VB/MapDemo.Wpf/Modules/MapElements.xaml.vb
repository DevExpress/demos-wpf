Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Globalization
Imports System.Linq
Imports System.Windows
Imports System.Windows.Threading
Imports DevExpress.Mvvm
Imports DevExpress.Mvvm.DataAnnotations
Imports DevExpress.Mvvm.POCO
Imports DevExpress.Xpf.Map

Namespace MapDemo
    Public Partial Class MapElements
        Inherits MapDemoModule
        Private dataGenerator As FlightMapDataGenerator

        Public Sub New()
            InitializeComponent()
            dataGenerator = ViewModelSource.Create(Function() New FlightMapDataGenerator())
            DataContext = dataGenerator
            dataGenerator.SpeedScale = Convert.ToDouble(tbSpeedScale.Value)
            AddHandler ModuleUnloaded, AddressOf MapElements_Unloaded
        End Sub

        Private Sub MapElements_Unloaded(sender As Object, e As RoutedEventArgs)
            dataGenerator.Dispose()
        End Sub
        Private Sub tbSpeedScale_EditValueChanged(sender As Object, e As DevExpress.Xpf.Editors.EditValueChangedEventArgs)
            If dataGenerator IsNot Nothing Then dataGenerator.SpeedScale = Convert.ToDouble(e.NewValue)
        End Sub
    End Class

    Public Class PlaneTrajectory
        Private _TrajectoryPresentation As DevExpress.Xpf.Map.MapPolyline
        Friend Class TrajectoryPart
            Private ReadOnly startPointField As GeoPoint
            Private ReadOnly endPointField As GeoPoint
            Private ReadOnly flightTimeField As Double
            Private ReadOnly courseField As Double

            Public ReadOnly Property StartPoint As GeoPoint
                Get
                    Return startPointField
                End Get
            End Property
            Public ReadOnly Property EndPoint As GeoPoint
                Get
                    Return endPointField
                End Get
            End Property
            Public ReadOnly Property FlightTime As Double
                Get
                    Return flightTimeField
                End Get
            End Property
            Public ReadOnly Property Course As Double
                Get
                    Return courseField
                End Get
            End Property

            Public Sub New(projection As ProjectionBase, startPoint As GeoPoint, endPoint As GeoPoint, speedInKmH As Double)
                startPointField = startPoint
                endPointField = endPoint
                Dim sizeInKm As Size = projection.GeoToKilometersSize(startPoint, New Size(Math.Abs(startPoint.Longitude - endPoint.Longitude), Math.Abs(startPoint.Latitude - endPoint.Latitude)))
                Dim partlength = Math.Sqrt(sizeInKm.Width * sizeInKm.Width + sizeInKm.Height * sizeInKm.Height)
                flightTimeField = partlength / speedInKmH
                courseField = Math.Atan2(endPoint.Longitude - startPoint.Longitude, endPoint.Latitude - startPoint.Latitude) * 180 / Math.PI
            End Sub
            Public Function GetPointByCurrentFlightTime(currentFlightTime As Double) As GeoPoint
                If currentFlightTime > FlightTime Then Return endPointField
                Dim ratio = currentFlightTime / FlightTime
                Return New GeoPoint(startPointField.Latitude + ratio * (endPointField.Latitude - startPointField.Latitude), startPointField.Longitude + ratio * (endPointField.Longitude - startPointField.Longitude))
            End Function
        End Class

        Private ReadOnly trajectory As List(Of TrajectoryPart) = New List(Of TrajectoryPart)()
        Private ReadOnly projection As SphericalMercatorProjection = New SphericalMercatorProjection()

        Public ReadOnly Property StartPoint As GeoPoint
            Get
                Return If(trajectory.Count > 0, trajectory(0).StartPoint, New GeoPoint(0, 0))
            End Get
        End Property
        Public ReadOnly Property EndPoint As GeoPoint
            Get
                Return If(trajectory.Count > 0, trajectory(trajectory.Count - 1).EndPoint, New GeoPoint(0, 0))
            End Get
        End Property
        Public ReadOnly Property FlightTime As Double
            Get
                Dim result = 0.0
                For Each part In trajectory
                    result += part.FlightTime
                Next
                Return result
            End Get
        End Property

        Public Property TrajectoryPresentation As MapPolyline
            Get
                Return _TrajectoryPresentation
            End Get
            Private Set(value As MapPolyline)
                _TrajectoryPresentation = value
            End Set
        End Property

        Public Sub New(points As CoordPointCollection, speedInKmH As Double)
            TrajectoryPresentation = New MapPolyline() With {
                .Points = points,
                .IsGeodesic = True
            }
            Dim geoPoints As List(Of GeoPoint) = TrajectoryPresentation.ActualPoints.Cast(Of GeoPoint)().ToList()
            For i = 0 To geoPoints.Count - 1 - 1
                trajectory.Add(New TrajectoryPart(projection, geoPoints(i), geoPoints(i + 1), speedInKmH))
            Next
        End Sub
        Public Function GetPointByCurrentFlightTime(currentFlightTime As Double) As GeoPoint
            Dim time = 0.0
            For i = 0 To trajectory.Count - 1 - 1
                If trajectory(i).FlightTime > currentFlightTime - time Then Return trajectory(i).GetPointByCurrentFlightTime(currentFlightTime - time)
                time += trajectory(i).FlightTime
            Next
            Return trajectory(trajectory.Count - 1).GetPointByCurrentFlightTime(currentFlightTime - time)
        End Function
        Public Function GetCourseByCurrentFlightTime(currentFlightTime As Double) As Double
            Dim time = 0.0
            For i = 0 To trajectory.Count - 1 - 1
                If trajectory(i).FlightTime > currentFlightTime - time Then Return trajectory(i).Course
                time += trajectory(i).FlightTime
            Next
            Return trajectory(trajectory.Count - 1).Course
        End Function
    End Class
    <POCOViewModel>
    Public Class PlaneInfo
        Inherits BindableBase
        Public Sub New()
            CurrentFlightTime = 0
            Course = 0
        End Sub

        Public Overridable Property CurrentFlightTime As Double
        Public Overridable Property Position As GeoPoint
        Public Overridable Property Course As Double

        Protected Sub OnCurrentFlightTimeChanged()
            UpdatePosition(CurrentFlightTime)
        End Sub
        Private Shared Function ConvertPlaneNameToFilePath(PlaneName As String) As String
            Dim result = PlaneName.Replace(" ", "")
            result = "../Images/Planes/" & result.Replace("-", "") & ".png"
            Return result
        End Function

        Private isLandedField As Boolean = False
        Private ReadOnly planeIDField As String
        Private ReadOnly nameField As String
        Private ReadOnly endPointNameField As String
        Private ReadOnly startPointNameField As String
        Private ReadOnly speedInKmHField As Double
        Private ReadOnly flightAltitudeField As Double
        Private ReadOnly imagePathField As String
        Private ReadOnly trajectoryField As PlaneTrajectory

        Public ReadOnly Property PlaneID As String
            Get
                Return planeIDField
            End Get
        End Property
        Public ReadOnly Property Name As String
            Get
                Return nameField
            End Get
        End Property
        Public ReadOnly Property EndPointName As String
            Get
                Return endPointNameField
            End Get
        End Property
        Public ReadOnly Property StartPointName As String
            Get
                Return startPointNameField
            End Get
        End Property
        Public ReadOnly Property StartPoint As GeoPoint
            Get
                Return trajectoryField.StartPoint
            End Get
        End Property
        Public ReadOnly Property EndPoint As GeoPoint
            Get
                Return trajectoryField.EndPoint
            End Get
        End Property
        Public ReadOnly Property SpeedKmH As Double
            Get
                Return If(isLandedField, 0.0, speedInKmHField)
            End Get
        End Property
        Public ReadOnly Property FlightAltitude As Double
            Get
                Return If(isLandedField, 0.0, flightAltitudeField)
            End Get
        End Property
        Public ReadOnly Property ImagePath As String
            Get
                Return imagePathField
            End Get
        End Property
        Public ReadOnly Property IsLanded As Boolean
            Get
                Return isLandedField
            End Get
        End Property
        Public ReadOnly Property TotalFlightTime As Double
            Get
                Return trajectoryField.FlightTime
            End Get
        End Property
        Public ReadOnly Property TrajectoryPresentation As MapPolyline
            Get
                Return trajectoryField.TrajectoryPresentation
            End Get
        End Property

        Public Sub New(name As String, id As String, endPointName As String, startPointName As String, speedInKmH As Double, flightAltitude As Double, points As CoordPointCollection)
            nameField = name
            planeIDField = id
            endPointNameField = endPointName
            startPointNameField = startPointName
            speedInKmHField = speedInKmH
            flightAltitudeField = flightAltitude
            trajectoryField = New PlaneTrajectory(points, speedInKmH)
            imagePathField = ConvertPlaneNameToFilePath(name)
            UpdatePosition(CurrentFlightTime)
        End Sub
        Private Sub UpdatePosition(flightTime As Double)
            isLandedField = flightTime >= trajectoryField.FlightTime
            Position = trajectoryField.GetPointByCurrentFlightTime(flightTime)
            Course = trajectoryField.GetCourseByCurrentFlightTime(flightTime)
        End Sub
    End Class
    <POCOViewModel>
    Public Class AirportInfo
        Public Overridable Property Location As GeoPoint
    End Class
    <POCOViewModel>
    Public Class FlightMapDataGenerator
        Inherits BindableBase
        Implements IDisposable
        Public Overridable Property Planes As ObservableCollection(Of PlaneInfo)
        Public Overridable Property Airports As ObservableCollection(Of AirportInfo)
        Public Overridable Property ActualAirPaths As ObservableCollection(Of MapItem)
        Public Overridable Property SelectedPlaneInfo As PlaneInfo
        Public Overridable Property SpeedScale As Double

        Protected Sub OnSelectedPlaneInfoChanged()
            Airports = If(SelectedPlaneInfo IsNot Nothing, New ObservableCollection(Of AirportInfo)() From {
                New AirportInfo() With {
                    .Location = SelectedPlaneInfo.StartPoint
                },
                New AirportInfo() With {
                    .Location = SelectedPlaneInfo.EndPoint
                }
            }, Nothing)
            ActualAirPaths = If(SelectedPlaneInfo IsNot Nothing, New ObservableCollection(Of MapItem)() From {
                SelectedPlaneInfo.TrajectoryPresentation
            }, Nothing)
        End Sub

        Const mSecPerHour As Double = 3600000

        Private ReadOnly timer As DispatcherTimer = New DispatcherTimer()
        Private ReadOnly planesInfo As ObservableCollection(Of PlaneInfo) = New ObservableCollection(Of PlaneInfo)()
        Private lastTime As Date

        Public Sub New()
            LoadFromXML()
            AddHandler timer.Tick, New EventHandler(AddressOf OnTimedEvent)
            timer.Interval = New TimeSpan(0, 0, 2)
            lastTime = Date.Now
            timer.Start()
            If Planes IsNot Nothing Then SelectedPlaneInfo = Planes(1)
        End Sub
        Private Sub LoadFromXML()
            Dim document = LoadXmlFromResources("/Data/FlightMap.xml")
            If document IsNot Nothing Then
                For Each element In document.Element("Planes").Elements()
                    Dim points As CoordPointCollection = New CoordPointCollection()
                    For Each infoElement In element.Element("Path").Elements()
                        points.Add(New GeoPoint(Convert.ToDouble(infoElement.Element("Latitude").Value, CultureInfo.InvariantCulture), Convert.ToDouble(infoElement.Element("Longitude").Value, CultureInfo.InvariantCulture)))
                    Next

                    Dim info As PlaneInfo = ViewModelSource.Create(Function() New PlaneInfo(element.Element("PlaneName").Value, element.Element("PlaneID").Value, element.Element("EndPointName").Value, element.Element("StartPointName").Value, Convert.ToInt32(element.Element("Speed").Value), Convert.ToInt32(element.Element("Altitude").Value), points))
                    info.CurrentFlightTime = Convert.ToDouble(element.Element("CurrentFlightTime").Value, CultureInfo.InvariantCulture)
                    planesInfo.Add(info)
                Next
            End If
            Planes = planesInfo
        End Sub
        Private Sub OnTimedEvent(source As Object, e As EventArgs)
            Dim currentTime = Date.Now
            Dim interval = currentTime.Subtract(lastTime)
            For Each info In planesInfo
                If Not info.IsLanded Then info.CurrentFlightTime += SpeedScale * interval.TotalMilliseconds / mSecPerHour
            Next
            lastTime = currentTime
        End Sub
        Public Sub Dispose() Implements IDisposable.Dispose
            timer.Stop()
            RemoveHandler timer.Tick, AddressOf OnTimedEvent
        End Sub
    End Class
End Namespace
