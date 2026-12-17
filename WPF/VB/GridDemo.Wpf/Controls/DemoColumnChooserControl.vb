Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.Grid
Imports System.Windows
Imports System.Windows.Controls



Namespace GridDemo
    Public Class DemoColumnChooserControl
        Inherits Control

        Private _ColunmChooserControl As DevExpress.Xpf.Grid.ColumnChooserControl
        Public Shared ReadOnly ViewProperty As DependencyProperty

        Shared Sub New()
            ViewProperty = DependencyProperty.Register("View", GetType(GridViewBase), GetType(DemoColumnChooserControl), New PropertyMetadata(Nothing))
        End Sub
        Public Sub New()
            DefaultStyleKey = GetType(DemoColumnChooserControl)
        End Sub

        Public Property View As GridViewBase
            Get
                Return CType(GetValue(ViewProperty), GridViewBase)
            End Get
            Set(value As GridViewBase)
                SetValue(ViewProperty, value)
            End Set
        End Property

        Friend Property ColunmChooserControl As ColumnChooserControl
            Get
                Return _ColunmChooserControl
            End Get
            Private Set(value As ColumnChooserControl)
                _ColunmChooserControl = value
            End Set
        End Property

        Public Overrides Sub OnApplyTemplate()
            MyBase.OnApplyTemplate()
            ColunmChooserControl = CType(GetTemplateChild("PART_ColumnChooserControl"), ColumnChooserControl)
        End Sub
    End Class
    Public Class DemoColumnChooser
        Implements IColumnChooser, IColumnChooserFactory
        Private ReadOnly columnChooserControl As DemoColumnChooserControl
        Public Sub New(columnChooserControl As DemoColumnChooserControl)
            Me.columnChooserControl = columnChooserControl
        End Sub
#Region "IColumnChooser Members"
        Private Sub Show() Implements IColumnChooser.Show
        End Sub
        Private Sub Hide() Implements IColumnChooser.Hide
        End Sub
        Private Sub ApplyState(state As IColumnChooserState) Implements IColumnChooser.ApplyState
        End Sub
        Private Sub SaveState(state As IColumnChooserState) Implements IColumnChooser.SaveState
        End Sub
        Private Sub Destroy() Implements IColumnChooser.Destroy
        End Sub
        Private ReadOnly Property TopContainer As UIElement Implements IColumnChooser.TopContainer
            Get
                Return columnChooserControl.ColunmChooserControl
            End Get
        End Property
#End Region

#Region "IColumnChooserFactory Members"
        Private Function Create(owner As Control) As IColumnChooser Implements IColumnChooserFactory.Create
            Return Me
        End Function
#End Region
    End Class
End Namespace
