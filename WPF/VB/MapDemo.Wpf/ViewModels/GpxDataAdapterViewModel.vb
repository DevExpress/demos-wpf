Imports System
Imports System.ComponentModel
Imports System.Data
Imports System.IO
Imports System.Linq
Imports System.Windows
Imports DevExpress.Mvvm.DataAnnotations
Imports DevExpress.Mvvm.UI.Interactivity
Imports DevExpress.Xpf.Charts
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.Map

Namespace MapDemo
    <POCOViewModel>
    Public Class GpxDataAdapterViewModel
        Private highlightedPoint As MapDot

        Public Overridable Property Storage As MapItemStorage
        Public Overridable Property Activities As DataTable
        Public Overridable Property Info As GpxTrackInfo
        Public Overridable Property CurrentTrackUri As Uri
        Public Overridable Property CurrentActivity As DataRowView
        Public Overridable Property IsMovingPointVisible As Boolean
        Public Overridable Property MovingPointLocation As GeoPoint

        Public Sub New()
            FillActivities()
        End Sub

        Private Sub PopulatePoints(track As MapPath)
            Dim titleTemplate = XamlHelper.GetTemplate("<Grid> <TextBlock Text=""{Binding Path=Text}"" Foreground=""White"" HorizontalAlignment=""Center"" VerticalAlignment=""Center""/> </Grid>")

            Dim points = CType(CType(track.Data, MapPathGeometry).Figures(0).Segments(0), MapPolyLineSegment).Points
            Dim storage As MapItemStorage = New MapItemStorage()
            highlightedPoint = New MapDot() With {
                .Visible = False,
                .Size = 14
            }
            highlightedPoint.Location = points.First()
            storage.Items.Add(highlightedPoint)
            storage.Items.Add(New MapDot() With {
                .Location = points.First(),
                .Size = 20,
                .TitleOptions = New ShapeTitleOptions() With {
                    .Pattern = "A",
                    .VisibilityMode = VisibilityMode.Visible,
                    .Template = titleTemplate
                }
            })

            storage.Items.Add(New MapDot() With {
                .Location = points.Last(),
                .Size = 20,
                .TitleOptions = New ShapeTitleOptions() With {
                    .Pattern = "B",
                    .VisibilityMode = VisibilityMode.Visible,
                    .Template = titleTemplate
                }
            })
            Me.Storage = storage
        End Sub
        Private Sub FillActivities()
            Dim xmlDataSet As DataSet = New DataSet("XML DataSet")
            xmlDataSet.ReadXml(Application.GetResourceStream(New Uri(CreateGpxDataPath("Activities.xml"), UriKind.RelativeOrAbsolute)).Stream)
            Dim activities = xmlDataSet.Tables("Activity")
            activities.Columns("Data").ColumnMapping = MappingType.Hidden
            Me.Activities = activities
            CurrentActivity = activities.DefaultView(0)
        End Sub
        Private Function CreateGpxDataPath(fileName As String) As String
            Return Path.Combine("/MapDemo;component/Data/Gpx/", fileName)
        End Function
        Protected Sub OnIsMovingPointVisibleChanged()
            highlightedPoint.Visible = IsMovingPointVisible
        End Sub
        Protected Sub OnMovingPointLocationChanged()
            If MovingPointLocation IsNot Nothing Then highlightedPoint.Location = MovingPointLocation
        End Sub
        Protected Sub OnCurrentActivityChanged()
            Dim path = String.Empty
            If CurrentActivity IsNot Nothing Then path = TryCast(CurrentActivity("Data"), String)
            Dim uri As Uri = If(String.IsNullOrEmpty(path), Nothing, New Uri(CreateGpxDataPath(path & ".gpx"), UriKind.RelativeOrAbsolute))
            CurrentTrackUri = uri
        End Sub
        Public Sub OnShapesLoaded(sender As Object, e As ShapesLoadedEventArgs)
            PopulatePoints(TryCast(e.Shapes.First(), MapPath))
            Info = Calculate(TryCast(sender, IListSource))
        End Sub
    End Class

    Public Class GpxTrackInfo
        Public Property Duration As TimeSpan
        Public Property Distance As Double
        Public Property AverageHeartRate As Integer
        Public Property MinHeartRate As Integer
        Public Property MaxHeartRate As Integer
        Public Property AveragePace As TimeSpan
        Public Property MaxPace As TimeSpan
    End Class

    Public Module TrackInfoCalculator
        Public Function Calculate(source As IListSource) As GpxTrackInfo
            Dim info As GpxTrackInfo = New GpxTrackInfo()
            Dim data As DataView = TryCast(source.GetList(), DataView)
            If data Is Nothing Then Return info
            Dim durationSeconds = (CDate(data(data.Count - 1)("time")) - CDate(data(0)("time"))).TotalSeconds
            info.Duration = TimeSpan.FromSeconds(CLng(durationSeconds))
            info.Distance = CDbl(data(data.Count - 1)("gpxdata:distance")) - CDbl(data(0)("gpxdata:distance"))
            CalculatePace(data, info)
            CalculateHeartRate(data, info)
            info.Distance /= 1000
            Return info
        End Function
        Private Sub CalculateHeartRate(data As DataView, info As GpxTrackInfo)
            Dim heartRate = "gpxtpx:hr"
            If Not data.Table.Columns.Contains(heartRate) Then Return
            Dim minHeartRate = Convert.ToInt32(data(0)(heartRate)), maxHeartRate = minHeartRate, heartRateSum = 0
            For Each row As DataRowView In data
                minHeartRate = Math.Min(minHeartRate, Convert.ToInt32(row(heartRate)))
                maxHeartRate = Math.Max(maxHeartRate, Convert.ToInt32(row(heartRate)))
                heartRateSum += Convert.ToInt32(row(heartRate))
            Next
            info.MinHeartRate = minHeartRate
            info.MaxHeartRate = maxHeartRate
            info.AverageHeartRate = heartRateSum \ data.Count
        End Sub
        Private Sub CalculatePace(data As DataView, info As GpxTrackInfo)
            If Not data.Table.Columns.Contains("Pace") Then data.Table.Columns.Add("Pace")
            Dim distance = "gpxdata:distance", time = "time"
            Dim window = 10
            Dim minTicks = Long.MaxValue
            For i = 1 To window - 1
                Dim d = CDbl(data(i)(distance)) - CDbl(data(i - 1)(distance))
                Dim pace = TimeSpan.FromMilliseconds(0)
                If d > Double.Epsilon Then
                    Dim dTime = CDate(data(i)(time)) - CDate(data(i - 1)(time))
                    pace = TimeSpan.FromMinutes(dTime.TotalMinutes / (d * 0.001))
                    minTicks = Math.Min(minTicks, pace.Ticks)
                End If
                data(i)("Pace") = pace
            Next
            For j = window To data.Count - 1
                Dim d = CDbl(data(j)(distance)) - CDbl(data(j - window)(distance))
                Dim dTime = CDate(data(j)(time)) - CDate(data(j - window)(time))
                Dim pace = TimeSpan.FromMinutes(dTime.TotalMinutes / (d * 0.001))
                minTicks = Math.Min(minTicks, pace.Ticks)
                data(j)("Pace") = pace
            Next
            info.AveragePace = TimeSpan.FromMinutes(info.Duration.TotalMinutes / (info.Distance * 0.001))
            info.MaxPace = TimeSpan.FromTicks(minTicks)
        End Sub
    End Module

    Public Class MapCrosshairBehavior
        Inherits Behavior(Of ChartControl)
        Public Shared ReadOnly IsMovingPointVisibleProperty As DependencyProperty = DependencyProperty.Register("IsMovingPointVisible", GetType(Boolean), GetType(MapCrosshairBehavior), New PropertyMetadata(False))
        Public Shared ReadOnly MovingPointLocationProperty As DependencyProperty = DependencyProperty.Register("MovingPointLocation", GetType(GeoPoint), GetType(MapCrosshairBehavior), New PropertyMetadata(Nothing))

        Public Property IsMovingPointVisible As Boolean
            Get
                Return GetValue(IsMovingPointVisibleProperty)
            End Get
            Set(value As Boolean)
                SetValue(IsMovingPointVisibleProperty, value)
            End Set
        End Property
        Public Property MovingPointLocation As GeoPoint
            Get
                Return CType(GetValue(MovingPointLocationProperty), GeoPoint)
            End Get
            Set(value As GeoPoint)
                SetValue(MovingPointLocationProperty, value)
            End Set
        End Property

        Private Sub OnCustomDrawCrosshair(sender As Object, e As CustomDrawCrosshairEventArgs)
            If e.CrosshairElementGroups.Count > 0 Then
                Dim sourceItem = CType(e.CrosshairElementGroups(0).CrosshairElements(0).SeriesPoint.Tag, DataRowView)
                MovingPointLocation = New GeoPoint(CDbl(sourceItem("lat")), CDbl(sourceItem("lon")))
            End If
        End Sub

        Private Sub OnMouseMove(sender As Object, e As Input.MouseEventArgs)
            IsMovingPointVisible = AssociatedObject.CalcHitInfo(e.GetPosition(AssociatedObject)).InDiagram
        End Sub

        Protected Overrides Sub OnAttached()
            MyBase.OnAttached()
            AddHandler AssociatedObject.MouseMove, AddressOf OnMouseMove
            AddHandler AssociatedObject.CustomDrawCrosshair, AddressOf OnCustomDrawCrosshair
        End Sub

        Protected Overrides Sub OnDetaching()
            RemoveHandler AssociatedObject.MouseMove, AddressOf OnMouseMove
            RemoveHandler AssociatedObject.CustomDrawCrosshair, AddressOf OnCustomDrawCrosshair
            MyBase.OnDetaching()
        End Sub
    End Class
End Namespace
