Imports System.Collections.Generic
Imports System.Linq
Imports DevExpress.DemoData.Models
Imports DevExpress.Mvvm
#If NET
Imports Microsoft.EntityFrameworkCore
#Else
using System.Data.Entity;
#End If

Namespace EditorsDemo
    Public Class SpinEditModuleViewModel
        Inherits ViewModelBase
        Public Sub New()
            If IsInDesignMode Then
                OrderDetails = New List(Of OrderDetail)()
                Products = New List(Of Product)()
                Return
            End If
            Dim context = NWindContext.Create()
            ' Untracked copies: the grid edits UnitPrice, Quantity and Discount, which are part of the OrderDetail key.
            ' Editing tracked entities of the shared NWindContext breaks every module that queries it later.
            OrderDetails = context.OrderDetails.AsNoTracking().ToList()
            Products = context.Products.AsNoTracking().ToList()
        End Sub
        Public ReadOnly Property OrderDetails As IList(Of OrderDetail)
        Public ReadOnly Property Products As IList(Of Product)
    End Class
End Namespace
