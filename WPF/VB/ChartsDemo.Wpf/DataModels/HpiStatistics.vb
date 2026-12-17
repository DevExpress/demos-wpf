Imports System
Imports System.Collections.Generic
Imports System.Globalization

Namespace ChartsDemo
    Friend Module HPIStatistics
        Public Function Load() As List(Of HpiStatisticsItem)
            Dim document = LoadXmlFromResources("/Data/HPI.xml")
            Dim result As List(Of HpiStatisticsItem) = New List(Of HpiStatisticsItem)()
            If document IsNot Nothing Then
                For Each element In document.Element("G20HPIs").Elements()
                    Dim country = element.Element("Country").Value
                    Dim population = Integer.Parse(element.Element("Population").Value) / 1000000.0R
                    Dim hpi = Convert.ToDouble(element.Element("HPI").Value, CultureInfo.InvariantCulture)
                    Dim product = Convert.ToDecimal(element.Element("Product").Value, CultureInfo.InvariantCulture)
                    result.Add(New HpiStatisticsItem(country, population, hpi, product, String.Format("{0:n2}", hpi)))
                Next
            End If
            Return result
        End Function
    End Module

    Public Class HpiStatisticsItem
        Private _Country As String, _Population As Double, _HPI As Double, _HPIHint As String, _Product As Decimal

        Public Property Country As String
            Get
                Return _Country
            End Get
            Private Set(value As String)
                _Country = value
            End Set
        End Property

        Public Property Population As Double
            Get
                Return _Population
            End Get
            Private Set(value As Double)
                _Population = value
            End Set
        End Property

        Public Property HPI As Double
            Get
                Return _HPI
            End Get
            Private Set(value As Double)
                _HPI = value
            End Set
        End Property

        Public Property HPIHint As String
            Get
                Return _HPIHint
            End Get
            Private Set(value As String)
                _HPIHint = value
            End Set
        End Property

        Public Property Product As Decimal
            Get
                Return _Product
            End Get
            Private Set(value As Decimal)
                _Product = value
            End Set
        End Property

        Public Sub New(country As String, population As Double, hpi As Double, product As Decimal, hpiHint As String)
            Me.Country = country
            Me.Population = population
            Me.HPI = hpi
            Me.Product = product
            Me.HPIHint = hpiHint
        End Sub
    End Class
End Namespace
