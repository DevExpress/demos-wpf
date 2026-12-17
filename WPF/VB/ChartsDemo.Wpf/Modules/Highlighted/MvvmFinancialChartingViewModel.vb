Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Linq
Imports System.Windows.Threading
Imports DevExpress.Mvvm.POCO
Imports DevExpress.Xpf.Charts

Namespace ChartsDemo
    Public Class MvvmFinancialChartingViewModel
        Implements IChartDemoViewModel

        Private _StockData As System.Collections.ObjectModel.ObservableCollection(Of ChartsDemo.FinancialDataPoint), _AllIndicators As System.Collections.Generic.List(Of ChartsDemo.IndicatorItem), _SeparatePaneIndicators As System.Collections.Generic.List(Of ChartsDemo.IndicatorItem), _SideMarginsValue As Double
        Public Shared Function Create() As MvvmFinancialChartingViewModel
            Return ViewModelSource.Create(Function() New MvvmFinancialChartingViewModel())
        End Function

        Const InitialPointsOnScreen As Integer = 60
        Const MaxPointsOnScreen As Integer = 90

        Private ReadOnly timer As DispatcherTimer = ChartsDemoModule.CreateTimer()
        Private ReadOnly generator As RealTimeFinancialDataGenerator

        Public Property StockData As ObservableCollection(Of FinancialDataPoint)
            Get
                Return _StockData
            End Get
            Private Set(value As ObservableCollection(Of FinancialDataPoint))
                _StockData = value
            End Set
        End Property

        Public Property AllIndicators As List(Of IndicatorItem)
            Get
                Return _AllIndicators
            End Get
            Private Set(value As List(Of IndicatorItem))
                _AllIndicators = value
            End Set
        End Property

        Public Property SeparatePaneIndicators As List(Of IndicatorItem)
            Get
                Return _SeparatePaneIndicators
            End Get
            Private Set(value As List(Of IndicatorItem))
                _SeparatePaneIndicators = value
            End Set
        End Property

        Public Property SideMarginsValue As Double
            Get
                Return _SideMarginsValue
            End Get
            Private Set(value As Double)
                _SideMarginsValue = value
            End Set
        End Property

        Public Overridable Property VisualXRangeMin As Date
        Public Overridable Property VisualXRangeMax As Date
        Public Overridable Property AxisXMeasureUnit As DateTimeMeasureUnit
        Public Overridable Property AxisXMeasureUnitMultiplier As Integer
        Public Overridable Property CurrentPrice As Double
        Public Overridable Property PriceAxisYSideMargin As Double
        Public Overridable Property VolumeAxisYSideMargin As Double
        Public Overridable Property AxisXLabelPattern As String

        Protected Sub New()
            generator = New RealTimeFinancialDataGenerator()
            generator.ReadInitialData()
            StockData = generator.DataSource
            AddHandler timer.Tick, AddressOf Timer_Tick
            timer.Interval = New TimeSpan(0, 0, 0, 0, 41)
            AllIndicators = New List(Of IndicatorItem)() From {
                IndicatorItem.Create(IndicatorType.BollingerBands, "Bollinger Bands", "BB (20, 2)")
            }
            Dim cciLevels As List(Of Double) = New List(Of Double)() From {
                -100,
                100
            }
            Dim wrLevels As List(Of Double) = New List(Of Double)() From {
                -80,
                -20
            }
            SeparatePaneIndicators = New List(Of IndicatorItem)() From {
                IndicatorItem.Create(IndicatorType.CommodityChannelIndex, "Commodity Channel Index", "CCI (14)", cciLevels, -150, 150),
                IndicatorItem.Create(IndicatorType.WilliamsR, "Williams %R", "%R (14)", wrLevels, -100, 0)
            }
            AllIndicators.AddRange(SeparatePaneIndicators)
            SideMarginsValue = 2
            SetInitialState()
        End Sub

        Private Sub Timer_Tick(sender As Object, e As EventArgs)
            UpdateDataSource()
        End Sub
        Private Sub UpdateAxisXVisibility()
            Dim lastVisibleIndicatorFound = False
            For i = SeparatePaneIndicators.Count - 1 To -1 + 1 Step -1
                Dim indicatorItem = SeparatePaneIndicators(i)
                If Not lastVisibleIndicatorFound Then
                    indicatorItem.ShowXAxis = True
                    lastVisibleIndicatorFound = True
                Else
                    indicatorItem.ShowXAxis = False
                End If
            Next
        End Sub
        Private Sub UpdateVisualRangeAndSideMargins(unit As DateTimeMeasureUnit, multiplier As Integer)
            Dim priceAxisYSideMargin As Double = 0
            Dim volumeAxisYSideMargin As Double = 0
            Dim visualXRangeMax As Date = New Date()
            Dim visualXRangeMin As Date = New Date()
            Dim axisXLabelPattern = ""
            Select Case unit
                Case DateTimeMeasureUnit.Minute
                    priceAxisYSideMargin = 0.03 * multiplier
                    volumeAxisYSideMargin = 500 * multiplier
                    visualXRangeMax = Enumerable.Last(StockData).DateTimeStamp.AddMinutes(Math.Max(5, multiplier) * SideMarginsValue)
                    visualXRangeMin = visualXRangeMax.AddMinutes(-InitialPointsOnScreen * Math.Max(5, multiplier))
                    axisXLabelPattern = "{A:g}"
                Case DateTimeMeasureUnit.Hour
                    priceAxisYSideMargin = 1.8
                    volumeAxisYSideMargin = 30000
                    visualXRangeMax = Enumerable.Last(StockData).DateTimeStamp.AddHours(multiplier * SideMarginsValue)
                    visualXRangeMin = visualXRangeMax.AddHours(-InitialPointsOnScreen * multiplier)
                    axisXLabelPattern = "{A:d}"
            End Select
            Me.PriceAxisYSideMargin = priceAxisYSideMargin
            Me.VolumeAxisYSideMargin = volumeAxisYSideMargin
            Me.VisualXRangeMax = visualXRangeMax
            Me.VisualXRangeMin = visualXRangeMin
            Me.AxisXLabelPattern = axisXLabelPattern
        End Sub

        Public Sub SetInitialState()
            VisualXRangeMax = New Date() 'Force update
            VisualXRangeMin = New Date()
            AxisXMeasureUnit = DateTimeMeasureUnit.Minute
            AxisXMeasureUnitMultiplier = 5
            generator.Start()
            UpdateAxisXVisibility()
        End Sub
        Public Sub CheckVisualRangeOnZoom(e As XYDiagram2DBeforeZoomEventArgs)
            If Not (TypeOf e.Axis Is AxisX2D) Then Return
            If e.NewRange.Max - e.NewRange.Min > MaxPointsOnScreen Then e.Cancel = True
        End Sub
        Public Sub PauseTimer() Implements IChartDemoViewModel.PauseTimer
            timer.Stop()
        End Sub
        Public Sub ResumeTimer() Implements IChartDemoViewModel.ResumeTimer
            timer.Start()
        End Sub
        Public Sub Unload() Implements IChartDemoViewModel.Unload
            timer.Stop()
            generator.Stop()
            RemoveHandler timer.Tick, AddressOf Timer_Tick
        End Sub
        Public Sub UpdateDataSource() Implements IChartDemoViewModel.UpdateDataSource
            If generator IsNot Nothing Then generator.UpdateDataSource()
            CurrentPrice = Enumerable.Last(generator.DataSource).Close
        End Sub
        Protected Sub OnAxisXMeasureUnitChanged()
            UpdateVisualRangeAndSideMargins(AxisXMeasureUnit, AxisXMeasureUnitMultiplier)
        End Sub
        Protected Sub OnAxisXMeasureUnitMultiplierChanged()
            UpdateVisualRangeAndSideMargins(AxisXMeasureUnit, AxisXMeasureUnitMultiplier)
        End Sub
    End Class

    Public Class IndicatorItem
        Private _Type As ChartsDemo.IndicatorType, _Name As String, _LegendText As String, _SignalLineValues As System.Collections.Generic.List(Of Double), _YRangeMin As Double?, _YRangeMax As Double?

        Public Property Type As IndicatorType
            Get
                Return _Type
            End Get
            Private Set(value As IndicatorType)
                _Type = value
            End Set
        End Property

        Public Property Name As String
            Get
                Return _Name
            End Get
            Private Set(value As String)
                _Name = value
            End Set
        End Property

        Public Property LegendText As String
            Get
                Return _LegendText
            End Get
            Private Set(value As String)
                _LegendText = value
            End Set
        End Property
        Public Overridable Property ShowXAxis As Boolean

        Public Property SignalLineValues As List(Of Double)
            Get
                Return _SignalLineValues
            End Get
            Private Set(value As List(Of Double))
                _SignalLineValues = value
            End Set
        End Property

        Public Property YRangeMin As Double?
            Get
                Return _YRangeMin
            End Get
            Private Set(value As Double?)
                _YRangeMin = value
            End Set
        End Property

        Public Property YRangeMax As Double?
            Get
                Return _YRangeMax
            End Get
            Private Set(value As Double?)
                _YRangeMax = value
            End Set
        End Property

        Protected Sub New(indicatorType As IndicatorType, indicatorName As String, indicatorLegendText As String, signalLines As List(Of Double), yAxisRangeMin As Double?, yAxisRangeMax As Double?)
            Type = indicatorType
            Name = indicatorName
            LegendText = indicatorLegendText
            If signalLines Is Nothing Then
                SignalLineValues = New List(Of Double)()
            Else
                SignalLineValues = signalLines
            End If
            YRangeMin = yAxisRangeMin
            YRangeMax = yAxisRangeMax
        End Sub

        Public Shared Function Create(indicatorType As IndicatorType, indicatorName As String, indicatorLegendText As String, Optional signalLines As List(Of Double) = Nothing, Optional yAxisRangeMin As Double? = Nothing, Optional yAxisRangeMax As Double? = Nothing) As IndicatorItem
            Return ViewModelSource.Create(Function() New IndicatorItem(indicatorType, indicatorName, indicatorLegendText, signalLines, yAxisRangeMin, yAxisRangeMax))
        End Function
    End Class


    Public Enum IndicatorType
        CommodityChannelIndex
        WilliamsR
        BollingerBands
    End Enum
End Namespace
