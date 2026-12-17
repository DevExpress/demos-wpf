Imports System.Windows
Imports System.Windows.Input
Imports System.Windows.Media.Animation
Imports DevExpress.Mvvm.UI.Interactivity
Imports DevExpress.Xpf.Charts

Namespace ChartsDemo
    Public Class PieChartSelectionBehavior
        Inherits Behavior(Of ChartControl)
        Public Shared ReadOnly ExpandAnimationProperty As DependencyProperty = DependencyProperty.Register("ExpandAnimation", GetType(DoubleAnimation), GetType(PieChartSelectionBehavior), New PropertyMetadata(Nothing))
        Public Shared ReadOnly CollapseAnimationProperty As DependencyProperty = DependencyProperty.Register("CollapseAnimation", GetType(DoubleAnimation), GetType(PieChartSelectionBehavior), New PropertyMetadata(Nothing))

        Const clickDelta As Integer = 200

        Private mouseDownTime As Date

        Private ReadOnly Property Chart As ChartControl
            Get
                Return AssociatedObject
            End Get
        End Property

        Public Property ExpandAnimation As DoubleAnimation
            Get
                Return CType(GetValue(ExpandAnimationProperty), DoubleAnimation)
            End Get
            Set(value As DoubleAnimation)
                SetValue(ExpandAnimationProperty, value)
            End Set
        End Property
        Public Property CollapseAnimation As DoubleAnimation
            Get
                Return CType(GetValue(CollapseAnimationProperty), DoubleAnimation)
            End Get
            Set(value As DoubleAnimation)
                SetValue(CollapseAnimationProperty, value)
            End Set
        End Property

        Private Sub Chart_MouseDown(sender As Object, e As MouseButtonEventArgs)
            mouseDownTime = Date.Now
        End Sub
        Private Sub Chart_MouseUp(sender As Object, e As MouseButtonEventArgs)
            Dim hitInfo = Chart.CalcHitInfo(e.GetPosition(Chart))
            If hitInfo Is Nothing OrElse hitInfo.SeriesPoint Is Nothing OrElse Not IsClick(Date.Now) Then Return
            Dim distance = PieSeries.GetExplodedDistance(hitInfo.SeriesPoint)
            Dim storyBoard As Storyboard = New Storyboard()
            Dim animation = If(distance > 0, CollapseAnimation, ExpandAnimation)
            storyBoard.Children.Add(animation)
            Storyboard.SetTarget(animation, hitInfo.SeriesPoint)
            Call Storyboard.SetTargetProperty(animation, New PropertyPath(PieSeries.ExplodedDistanceProperty))
            storyBoard.Begin()
        End Sub
        Private Function IsClick(mouseUpTime As Date) As Boolean
            Return (mouseUpTime - mouseDownTime).TotalMilliseconds < clickDelta
        End Function

        Protected Overrides Sub OnAttached()
            MyBase.OnAttached()
            AddHandler Chart.MouseDown, AddressOf Chart_MouseDown
            AddHandler Chart.MouseUp, AddressOf Chart_MouseUp
        End Sub
    End Class
End Namespace
