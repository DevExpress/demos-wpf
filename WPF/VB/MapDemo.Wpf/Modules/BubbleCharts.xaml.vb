Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Windows.Data
Imports DevExpress.Xpf.Editors

Namespace MapDemo
    Public Partial Class BubbleCharts
        Inherits MapDemoModule
        Const MinMag As Double = 6.5
        Const MaxMag As Double = 9

        Private dataView As ICollectionView

        Public ReadOnly Property Data As ICollectionView
            Get
                Return dataView
            End Get
        End Property

        Public Sub New()
            InitializeComponent()
            lbYearsFilter.SelectAll()
            DataContext = Me
            SetData()
        End Sub
        Private Sub SetData()
            Dim earthquakes = EarthquakesData.Instance.Items
            dataView = CollectionViewSource.GetDefaultView(earthquakes)
            UpdateFilter(MinMag, MaxMag)
        End Sub
        Private Sub UpdateFilter(minMagnitude As Double, maxMagnitude As Double)
            If Data IsNot Nothing Then Data.Filter = Function(item)
                                                         Dim earthquake = CType(item, EarthquakeViewModel)
                                                         Return GetMagnitudeFilter(earthquake, minMagnitude, maxMagnitude) AndAlso GetYearFilter(earthquake, lbYearsFilter.SelectedItems)
                                                     End Function
        End Sub
        Private Function GetMagnitudeFilter(earthquake As EarthquakeViewModel, min As Double, max As Double) As Boolean
            Return earthquake.Magnitude >= min AndAlso earthquake.Magnitude <= max
        End Function
        Private Function GetYearFilter(earthquake As EarthquakeViewModel, selectedYears As IList(Of Object)) As Boolean
            For Each item As ListBoxEditItem In selectedYears
                Dim year = Convert.ToInt32(item.Tag)
                If earthquake.Year = year Then Return True
            Next
            Return False
        End Function
        Private Sub lbYearsFilter_EditValueChanged(sender As Object, e As EditValueChangedEventArgs)
            Update()
        End Sub
        Private Sub tbMagnitudeFilter_EditValueChanged(sender As Object, e As EditValueChangedEventArgs)
            Update()
        End Sub
        Private Sub Update()
            Dim range = CType(tbMagnitudeFilter.EditValue, TrackBarEditRange)
            UpdateFilter(range.SelectionStart, range.SelectionEnd)
        End Sub
    End Class
End Namespace
