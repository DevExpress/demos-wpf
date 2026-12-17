Imports System
Imports System.Globalization
Imports System.Windows
Imports System.Windows.Input
Imports DevExpress.Mvvm.UI.Interactivity
Imports DevExpress.Xpf.Charts

Namespace ChartsDemo

    Public Partial Class PieTab
        Inherits TabItemModule
        Public Sub New()
            InitializeComponent()
        End Sub
        Protected Overrides Sub OnSelected()
            MyBase.OnSelected()
            MainWindow.CommonRibbon.Init(chart)
        End Sub

        Private Sub chart_QueryChartCursor(sender As Object, e As QueryChartCursorEventArgs)
            Dim hitInfo = chart.CalcHitInfo(e.Position)
            If hitInfo IsNot Nothing AndAlso hitInfo.SeriesPoint IsNot Nothing Then e.Cursor = Cursors.Hand
        End Sub
        Private isAnimationCompletedField As Boolean = False
        Public Overrides ReadOnly Property IsAnimationCompleted As Boolean
            Get
                Return isAnimationCompletedField
            End Get
        End Property
        Private Sub Storyboard_Completed(sender As Object, e As EventArgs)
            isAnimationCompletedField = True
        End Sub
    End Class


    Friend Class ShowTotalInToTitleVisibleConverter
        Inherits ForwardOnlyValueConverter
        Public Overrides Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object
            If value Is Nothing OrElse Not (TypeOf value Is String) Then Return value
            Dim str = CStr(value)
            Return Equals(str, "Title")
        End Function
    End Class


    Friend Class ShowTotalInToPieTotalLabelVisibilityConverter
        Inherits ForwardOnlyValueConverter
        Public Overrides Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object
            If value Is Nothing OrElse Not (TypeOf value Is String) Then Return value
            Dim str = CStr(value)
            If Equals(str, "Label") Then
                Return Visibility.Visible
            Else
                Return Visibility.Collapsed
            End If
        End Function
    End Class


    Public Class PieChartRotationBehavior
        Inherits Behavior(Of ChartControl)
        Private ReadOnly Property Chart As ChartControl
            Get
                Return AssociatedObject
            End Get
        End Property
        Private ReadOnly Property Series As PieSeries2D
            Get
                Return CType(Chart.Diagram.Series(0), PieSeries2D)
            End Get
        End Property
        Private rotate As Boolean
        Private startPosition As Point

        Protected Overrides Sub OnAttached()
            MyBase.OnAttached()
            AddHandler Chart.MouseDown, AddressOf Chart_MouseDown
            AddHandler Chart.MouseMove, AddressOf Chart_MouseMove
            AddHandler Chart.MouseUp, AddressOf Chart_MouseUp
        End Sub

        Private Sub Chart_MouseDown(sender As Object, e As MouseButtonEventArgs)
            Dim position = e.GetPosition(Chart)
            Dim hitInfo = Chart.CalcHitInfo(position)
            If hitInfo IsNot Nothing AndAlso hitInfo.SeriesPoint IsNot Nothing Then
                rotate = True
                startPosition = position
            End If
        End Sub
        Private Sub Chart_MouseMove(sender As Object, e As MouseEventArgs)
            Dim position = e.GetPosition(Chart)
            Dim hitInfo = Chart.CalcHitInfo(position)
            If hitInfo IsNot Nothing AndAlso rotate Then
                Dim angleDelta = CalcAngle(startPosition, position)
                angleDelta *= If(Series.SweepDirection = PieSweepDirection.Clockwise, -1.0, 1.0)
                Dim newAngle = Series.Rotation + angleDelta
                If Math.Abs(newAngle) > 360 Then newAngle += -720 * Math.Sign(newAngle)
                Series.Rotation = newAngle
                startPosition = position
            End If
        End Sub
        Private Sub Chart_MouseUp(sender As Object, e As MouseButtonEventArgs)
            rotate = False
        End Sub
        Private Function CalcAngle(p1 As Point, p2 As Point) As Double
            Dim center = New Point(Chart.Diagram.ActualWidth / 2, Chart.ActualHeight / 2)
            Dim startVector = p1 - center
            Dim endVector = p2 - center
            Return Vector.AngleBetween(endVector, startVector)
        End Function
    End Class

End Namespace
