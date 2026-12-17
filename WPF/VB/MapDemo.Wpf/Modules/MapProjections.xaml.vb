Imports System
Imports System.Collections.Generic
Imports System.Windows
Imports System.Windows.Media
Imports System.Windows.Threading
Imports DevExpress.Demos.DayAndNightLineCalculator
Imports DevExpress.Map
Imports DevExpress.Mvvm
Imports DevExpress.Mvvm.DataAnnotations
Imports DevExpress.Mvvm.POCO
Imports DevExpress.Xpf.Map

Namespace MapDemo
    Public Partial Class MapProjections
        Inherits MapDemoModule
        Private ReadOnly viewModelField As DayAndNightViewModel

        Private ReadOnly Property ViewModel As DayAndNightViewModel
            Get
                Return viewModelField
            End Get
        End Property

        Public Sub New()
            InitializeComponent()
            viewModelField = ViewModelSource.Create(Function() New DayAndNightViewModel(Map))
            DataContext = viewModelField
        End Sub
        Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
            ViewModel.SetCurrentDateTime()
        End Sub
        Private Sub ButtonBackwardClick(sender As Object, e As RoutedEventArgs)
            ViewModel.SetPreviousDateTime()
        End Sub
        Private Sub ButtonForwardClick(sender As Object, e As RoutedEventArgs)
            ViewModel.SetNextDateTime()
        End Sub
        Private Sub OnProjectionChanged(sender As Object, e As DevExpress.Xpf.Grid.SelectedItemChangedEventArgs)
            If ViewModel IsNot Nothing Then Call Dispatcher.CurrentDispatcher.BeginInvoke(New Action(Sub() ViewModel.Update()))
        End Sub
    End Class
    <POCOViewModel>
    Public Class DayAndNightViewModel
        Inherits BindableBase
        Const DiscreteHoursStep As Double = 0.5
        Const SteadilyHoursStep As Double = 24.5
        Private ReadOnly mapField As MapControl
        Private ReadOnly gridDataField As MapItemStorage = New MapItemStorage()
        Private ReadOnly excludeFromSouth As List(Of MapItem) = New List(Of MapItem)()
        Private timer As DispatcherTimer

        Protected ReadOnly Property Map As MapControl
            Get
                Return mapField
            End Get
        End Property
        Public Overridable Property SunPosition As GeoPoint
        Public Overridable Property MoonPosition As GeoPoint
        Public Overridable Property DayAndNightLineVertices As CoordPointCollection
        Public Overridable Property IsSteady As Boolean
        Public Overridable Property DataContext As Object
        Public ReadOnly Property GridData As MapItemStorage
            Get
                Return gridDataField
            End Get
        End Property

        Protected Sub OnIsSteadyChanged()
            timer.IsEnabled = IsSteady
        End Sub
        Public Overridable Property ActualDateTime As Date
        Protected Sub OnActualDateTimeChanged()
            UpdateDayAndNightLine()
        End Sub

        Public Sub New(map As MapControl)
            mapField = map
            InitializeTimer()
            AddHandler Me.Map.Layers(0).DataLoaded, AddressOf DayAndNightViewModel_DataLoaded
            AddHandler Me.Map.Layers(0).Unloaded, AddressOf DayAndNightViewModel_Unloaded
            IsSteady = True
            SunPosition = New GeoPoint()
            MoonPosition = New GeoPoint()
            DayAndNightLineVertices = New CoordPointCollection()
            ActualDateTime = Date.UtcNow
            GenerateGrid()
        End Sub

        Private Sub DayAndNightViewModel_DataLoaded(sender As Object, e As DataLoadedEventArgs)
            For Each item As MapShape In CType(e, MapItemsLoadedEventArgs).Items
                Dim bounds As MapBounds = item.GetBounds()
                If bounds.Width > 359.0 AndAlso bounds.Bottom < -89.9 Then excludeFromSouth.Add(item)
            Next
            ZoomToFit()
        End Sub

        Private Sub InitializeTimer()
            timer = New DispatcherTimer With {
                .Interval = TimeSpan.FromMilliseconds(100),
                .IsEnabled = True
            }
            AddHandler timer.Tick, AddressOf OnTimerTick
        End Sub
        Private Sub UpdateDayAndNightLine()
            Dim sun3DPosition = CalculateSunPosition(ActualDateTime)
            Dim sunPosition As GeoPoint = New GeoPoint(sun3DPosition(1), sun3DPosition(0))
            Dim moonPosition = GetOppositePoint(sunPosition)
            Dim dayAndNightLineVertices = GetDayAndNightLineVertices(sunPosition, 0.1)
            Dim isNorthNight = CalculateIsNorthNight(sun3DPosition)
            If isNorthNight Then
                AddNorthContour(dayAndNightLineVertices)
            Else
                AddSouthContour(dayAndNightLineVertices)
            End If
            Me.SunPosition = sunPosition
            Me.MoonPosition = moonPosition
            Me.DayAndNightLineVertices = dayAndNightLineVertices
        End Sub
        Private Function GetOppositePoint(sunLocation As GeoPoint) As GeoPoint
            Dim lat = -sunLocation.Latitude
            Dim lon = sunLocation.Longitude + 180
            If lon > 180 Then lon -= 360
            Return New GeoPoint(lat, lon)
        End Function
        Private Function GetDayAndNightLineVertices(sunLocation As GeoPoint, [step] As Double) As CoordPointCollection
            Dim result As CoordPointCollection = New CoordPointCollection()
            Dim latitudes = GetDayAndNightLineLatitudes(sunLocation.Latitude, sunLocation.Longitude, [step])
            Dim lon As Double = -180
            For Each lat In latitudes
                result.Add(New GeoPoint(lat, lon))
                lon += [step]
            Next
            Return result
        End Function
        Private Sub AddNorthContour(dayAndNightLineVertices As CoordPointCollection)
            Dim initLat = Math.Ceiling(CType(dayAndNightLineVertices(dayAndNightLineVertices.Count - 1), GeoPoint).Latitude)
            For latForward = initLat To 90.0
                dayAndNightLineVertices.Add(New GeoPoint(latForward, 180))
            Next
            For lon As Double = 180 To -180 Step -1
                dayAndNightLineVertices.Add(New GeoPoint(90, lon))
            Next
            initLat = Math.Ceiling(CType(dayAndNightLineVertices(0), GeoPoint).Latitude)
            For latBackward = 90 To initLat Step -1
                dayAndNightLineVertices.Add(New GeoPoint(latBackward, -180))
            Next
        End Sub
        Private Sub AddSouthContour(dayAndNightLineVertices As CoordPointCollection)
            Dim initLat = Math.Ceiling(CType(dayAndNightLineVertices(dayAndNightLineVertices.Count - 1), GeoPoint).Latitude)
            For lat = initLat To -90.0 Step -1
                dayAndNightLineVertices.Add(New GeoPoint(lat, 180))
            Next
            For lon As Double = 180 To -180 Step -1
                dayAndNightLineVertices.Add(New GeoPoint(-90, lon))
            Next
            initLat = Math.Ceiling(CType(dayAndNightLineVertices(0), GeoPoint).Latitude)
            For lat = -90 To initLat
                dayAndNightLineVertices.Add(New GeoPoint(lat, -180))
            Next
        End Sub
        Private Function GetNextDateTime(dt As Date) As Date
            Return dt.AddHours(If(IsSteady, SteadilyHoursStep, DiscreteHoursStep))
        End Function
        Private Function GetPreviousDateTime(dt As Date) As Date
            Return dt.AddHours(-DiscreteHoursStep)
        End Function
        Private Sub GenerateGrid()
            Dim gridBrush As Brush = New SolidColorBrush(Color.FromArgb(50, 255, 255, 255))
            gridBrush.Freeze()
            GenerateLatitudes(gridDataField, gridBrush)
            GenerateLongitudes(gridDataField, gridBrush)
        End Sub
        Private Sub SetVisibleEx(value As Boolean)
            excludeFromSouth.ForEach(Sub(item) item.Visible = value)
        End Sub
        Private Sub ZoomToFit()
            Map.EnableZooming = True
            Map.ZoomToFitLayerItems(0.3)
            Map.EnableZooming = False
        End Sub
        Private Sub OnTimerTick(sender As Object, e As EventArgs)
            ActualDateTime = GetNextDateTime(ActualDateTime)
        End Sub
        Private Sub DayAndNightViewModel_Unloaded(sender As Object, e As RoutedEventArgs)
            timer.Stop()
            RemoveHandler timer.Tick, AddressOf OnTimerTick
        End Sub
        Private Shared Sub GenerateLatitudes(gridData As MapItemStorage, gridColor As Brush)
            For i As Double = -90 To 90 Step 10
                Dim points As CoordPointCollection = New CoordPointCollection()
                For x = -180 To 180
                    points.Add(New GeoPoint(i, x))
                Next
                Dim line As MapPolyline = New MapPolyline() With {
                    .Points = points,
                    .StrokeStyle = New StrokeStyle() With {
                        .Thickness = 1
                    },
                    .Stroke = gridColor,
                    .IsGeodesic = False
                }
                gridData.Items.Add(line)
            Next
        End Sub
        Private Shared Sub GenerateLongitudes(gridData As MapItemStorage, gridColor As Brush)
            For i As Double = -180 To 180 Step 10
                Dim points As CoordPointCollection = New CoordPointCollection()
                For y = -90 To 90
                    points.Add(New GeoPoint(y, i))
                Next
                Dim line As MapPolyline = New MapPolyline() With {
                    .Points = points,
                    .StrokeStyle = New StrokeStyle() With {
                        .Thickness = 1
                    },
                    .Stroke = gridColor,
                    .IsGeodesic = False
                }
                gridData.Items.Add(line)
            Next
        End Sub
        Public Sub SetCurrentDateTime()
            IsSteady = False
            ActualDateTime = Date.UtcNow
        End Sub
        Public Sub SetPreviousDateTime()
            IsSteady = False
            ActualDateTime = GetPreviousDateTime(ActualDateTime)
        End Sub
        Public Sub SetNextDateTime()
            IsSteady = False
            ActualDateTime = GetNextDateTime(ActualDateTime)
        End Sub
        Public Sub Update()
            Dim cs = CType(Map.CoordinateSystem, GeoMapCoordinateSystem)
            SetVisibleEx(Not (TypeOf cs.Projection Is NorthPole))
            ZoomToFit()
            If TypeOf cs.Projection Is LambertAzimuthalEqualAreaProjectionBase Then Map.CenterPoint = New GeoPoint(CType(cs.Projection, LambertAzimuthalEqualAreaProjectionBase).OriginLatitude, CType(cs.Projection, LambertAzimuthalEqualAreaProjectionBase).CentralMeridian)
        End Sub
    End Class

    Public Class Projection
        Public Property Name As String
        Public Property PrjInstance As ProjectionBase
        Public Property ParentPrjName As String
    End Class

    Public Class SouthPole
        Inherits LambertAzimuthalEqualAreaProjectionBase
        Protected Overrides ReadOnly Property IsPredefined As Boolean
            Get
                Return False
            End Get
        End Property
        Public Sub New()
            OriginLatitude = -90.0
            BoundingBox = New MapBounds(-180.0, -90.0, 180.0, 0.0)
        End Sub
        Public Overrides Function MapUnitToGeoPoint(mapPoint As MapUnit) As GeoPoint
            Dim res = MyBase.MapUnitToGeoPoint(mapPoint)
            If mapPoint.X > 0.5 AndAlso mapPoint.Y > 0.5 Then res = New GeoPoint(res.GetY(), 180.0 + res.GetX())
            If mapPoint.X <= 0.5 AndAlso mapPoint.Y > 0.5 Then res = New GeoPoint(res.GetY(), res.GetX() - 180.0)
            Return res
        End Function
    End Class

    Public Class NorthPole
        Inherits LambertAzimuthalEqualAreaProjectionBase
        Protected Overrides ReadOnly Property IsPredefined As Boolean
            Get
                Return False
            End Get
        End Property
        Public Sub New()
            OriginLatitude = 90.0
            BoundingBox = New MapBounds(-180.0, 0.0, 180.0, 90.0)
        End Sub
        Public Overrides Function MapUnitToGeoPoint(mapPoint As MapUnit) As GeoPoint
            Dim res = MyBase.MapUnitToGeoPoint(mapPoint)
            If mapPoint.X >= 0.5 AndAlso mapPoint.Y < 0.5 Then res = New GeoPoint(res.GetY(), 180.0 + res.GetX())
            If mapPoint.X < 0.5 AndAlso mapPoint.Y < 0.5 Then res = New GeoPoint(res.GetY(), res.GetX() - 180.0)
            Return res
        End Function
    End Class
End Namespace
