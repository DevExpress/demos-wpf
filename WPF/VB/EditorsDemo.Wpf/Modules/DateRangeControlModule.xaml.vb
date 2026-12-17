Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Linq
Imports DevExpress.Data.Utils
Imports DevExpress.Mvvm.Native
Imports DevExpress.Xpf.Editors

Namespace EditorsDemo
    Public Partial Class DateRangeControlModule
        Public Sub New()
            InitializeComponent()

            DateRangeControl.PredefinedRanges.Clear()
            DateRangeControl.PredefinedRanges.Add(New PredefinedDateRange("1 week", Date.Today.AddDays(-6), Date.Today))
            DateRangeControl.PredefinedRanges.Add(New PredefinedDateRange("2 weeks", Date.Today.AddDays(-13), Date.Today))
            DateRangeControl.PredefinedRanges.Add(New PredefinedDateRange("1 month", Date.Today.AddMonths(-1), Date.Today))
            DateRangeControl.PredefinedRanges.Add(New PredefinedDateRange("3 months", Date.Today.AddMonths(-3), Date.Today))
        End Sub
    End Class

    Friend Class ChartViewModel
        Public Sub New()
            Min = Date.Today.AddMonths(-12)
            Max = Date.Today

            FullSeries = New List(Of DataPoint)()
            Dim rand = NonCryptographicRandom.Default
            Dim [date] = Min

            While [date] <= Max
                FullSeries.Add(New DataPoint With {
                    .[Date] = [date],
                    .Value = 1000 + rand.Next(-5, 5)
                })
                [date] = [date].AddDays(1)
            End While
            Start = Date.Today.AddDays(-6)
            [End] = Date.Today

            Update()
        End Sub

        Private ReadOnly FullSeries As List(Of DataPoint)

        Public ReadOnly Property Series As ObservableCollection(Of DataPoint) = New ObservableCollection(Of DataPoint)()

        Public ReadOnly Property Min As Date

        Public ReadOnly Property Max As Date

        Private startField As Date?
        Public Property Start As Date?
            Get
                Return startField
            End Get
            Set(value As Date?)
                startField = value
                Update()
            End Set
        End Property

        Private endField As Date?
        Public Property [End] As Date?
            Get
                Return endField
            End Get
            Set(value As Date?)
                endField = value
                Update()
            End Set
        End Property

        Private Sub Update()
            Dim min = If(Start, Me.Min)
            Dim max = If([End], Me.Max)
            Series.Clear()
            FullSeries.Where(Function(dp) dp.Date >= min AndAlso dp.Date <= max).ForEach(New Action(Of DataPoint)(AddressOf Series.Add))
        End Sub
    End Class

    Public Class DataPoint
        Public Property [Date] As Date
        Public Property Value As Integer
    End Class
End Namespace
