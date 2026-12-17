Imports DevExpress.DemoData.Models
Imports DevExpress.Mvvm
Imports DevExpress.Mvvm.DataAnnotations
Imports DevExpress.Xpf.Core.FilteringUI
Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Linq.Expressions

Namespace EditorsDemo.FilterBehavior
    Public Class FilterBehaviorViewModelDataViewModel
        Inherits ViewModelBase
        Private _Categories As System.Collections.Generic.List(Of String)
        Public Property Products As List(Of ProductInfo)
            Get
                Return GetValue(Of List(Of ProductInfo))()
            End Get
            Private Set(value As List(Of ProductInfo))
                SetValue(value)
            End Set
        End Property
        Public Property ProductsCount As Integer
            Get
                Return GetValue(Of Integer)()
            End Get
            Private Set(value As Integer)
                SetValue(value)
            End Set
        End Property

        Public Property Categories As List(Of String)
            Get
                Return _Categories
            End Get
            Private Set(value As List(Of String))
                _Categories = value
            End Set
        End Property

        Public Sub New()
            Dim context = New NWindContext()
            Categories = context.Categories.[Select](Function(category) category.CategoryName).ToList()
        End Sub

        <Command>
        Public Sub ShowProducts()
            Products = GetProductsQuery().ToList()
        End Sub

        Friend Function GetCategoryUniqueValues() As IList(Of CountedValue)
            Return GetProductsQueryCore().GroupBy(Function(x) x.CategoryName).[Select](Function(x) New With {x.Key,
.Count = x.Count()
                }).ToList().[Select](Function(x) New CountedValue(x.Key, x.Count)).ToList()
        End Function

        Private filterExpression As Expression(Of Func(Of ProductInfo, Boolean))
        Friend Sub SetFilter(filterExpression As Expression(Of Func(Of ProductInfo, Boolean)))
            Me.filterExpression = filterExpression
            ProductsCount = GetProductsQuery().Count()
        End Sub

        Private Function GetProductsQuery() As IQueryable(Of ProductInfo)
            If filterExpression Is Nothing Then Return Enumerable.Empty(Of ProductInfo)().AsQueryable()
            Return GetProductsQueryCore().Where(filterExpression)
        End Function

        Private Shared Function GetProductsQueryCore() As IQueryable(Of ProductInfo)
            Dim context = New NWindContext()
            Return context.Products.[Select](Function(product) New ProductInfo With {
    .ProductName = product.ProductName,
    .CategoryName = product.Category.CategoryName,
    .Discontinued = product.Discontinued,
    .CategoryPicture = product.Category.Icon25
})
        End Function
    End Class
End Namespace
