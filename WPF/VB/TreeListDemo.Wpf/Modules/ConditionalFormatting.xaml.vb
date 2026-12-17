Imports System.Collections.Generic

Namespace TreeListDemo
    Public Partial Class ConditionalFormatting
        Inherits TreeListDemoModule
        Public Sub New()
            InitializeComponent()
            MainWindow.InitRibbon(treeList)
        End Sub
    End Class

    Public Class SalesDataViewModel
        Private _SalesData As System.Collections.Generic.IList(Of TreeListDemo.SalesData)
        Public Sub New()
            SalesData = SalesDataGenerator.CreateData()
        End Sub

        Public Property SalesData As IList(Of SalesData)
            Get
                Return _SalesData
            End Get
            Private Set(value As IList(Of SalesData))
                _SalesData = value
            End Set
        End Property
    End Class
End Namespace
