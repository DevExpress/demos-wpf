Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Media
Imports System.Windows.Media.Imaging
Imports DevExpress.DemoData.Models.Vehicles
Imports DevExpress.Mvvm.DataAnnotations
Imports DevExpress.Mvvm.POCO

Namespace WindowsUIDemo
    Public Partial Class AppBarCommands
        Inherits WindowsUIDemoModule
        Public Sub New()
            InitializeComponent()
        End Sub
    End Class
    <POCOViewModel>
    Public Class PhotoCollection
        Private Shared converter As ImageSourceConverter = New ImageSourceConverter()
        Public Overridable Property Photos As List(Of Photo)
        Public Overridable Property SelectedItem As Photo
        Public Sub New()
            If IsInDesignMode() Then Return
            Dim context = New VehiclesContext()
            Photos = context.Models.ToList().[Select](Function(x) ViewModelSource.Create(Function() New Photo With {
                .Caption = x.Name,
                .Source = CType(converter.ConvertFrom(x.Photo), ImageSource),
                .ViewSize = New Size(150, 100),
                .Model = x
            })).ToList()
        End Sub
        <Command>
        Public Sub RotateClockwise()
            If SelectedItem IsNot Nothing Then
                Select Case SelectedItem.Rotation
                    Case Rotation.Rotate0
                        SelectedItem.Rotation = Rotation.Rotate90
                    Case Rotation.Rotate90
                        SelectedItem.Rotation = Rotation.Rotate180
                    Case Rotation.Rotate180
                        SelectedItem.Rotation = Rotation.Rotate270
                    Case Rotation.Rotate270
                        SelectedItem.Rotation = Rotation.Rotate0
                End Select
            End If
        End Sub
        <Command>
        Public Sub RotateCounterclockwise()
            If SelectedItem IsNot Nothing Then
                Select Case SelectedItem.Rotation
                    Case Rotation.Rotate0
                        SelectedItem.Rotation = Rotation.Rotate270
                    Case Rotation.Rotate90
                        SelectedItem.Rotation = Rotation.Rotate0
                    Case Rotation.Rotate180
                        SelectedItem.Rotation = Rotation.Rotate90
                    Case Rotation.Rotate270
                        SelectedItem.Rotation = Rotation.Rotate180
                End Select
            End If
        End Sub
        <Command>
        Public Sub Rotate180()
            If SelectedItem IsNot Nothing Then
                Select Case SelectedItem.Rotation
                    Case Rotation.Rotate0
                        SelectedItem.Rotation = Rotation.Rotate180
                    Case Rotation.Rotate90
                        SelectedItem.Rotation = Rotation.Rotate270
                    Case Rotation.Rotate180
                        SelectedItem.Rotation = Rotation.Rotate0
                    Case Rotation.Rotate270
                        SelectedItem.Rotation = Rotation.Rotate90
                End Select
            End If
        End Sub
        <Command>
        Public Sub RotateReset()
            If SelectedItem IsNot Nothing Then
                SelectedItem.Rotation = Rotation.Rotate0
            End If
        End Sub
        <Command>
        Public Sub ZoomIn()
            If SelectedItem IsNot Nothing Then SelectedItem.Scale += 0.1
        End Sub
        <Command>
        Public Sub ZoomOut()
            If SelectedItem IsNot Nothing Then SelectedItem.Scale = Math.Max(0.1, SelectedItem.Scale - 0.1)
        End Sub
        <Command>
        Public Sub ResetScale()
            If SelectedItem IsNot Nothing Then SelectedItem.Scale = 1
        End Sub
        <Command>
        Public Sub Print()
            If SelectedItem Is Nothing Then Return
            Dim printDialog As PrintDialog = New PrintDialog()
            If printDialog.ShowDialog() = True Then
                printDialog.PrintVisual(New Image() With {
                    .Source = SelectedItem.Source
                }, SelectedItem.Caption)
            End If
        End Sub
        <Command>
        Public Sub Flip()
            If SelectedItem IsNot Nothing Then SelectedItem.Flip = Not SelectedItem.Flip
        End Sub
    End Class
    <POCOViewModel>
    Public Class Photo
        Public Property Source As ImageSource
        Public Property Caption As String
        Public Property ViewSize As Size
        Public Overridable Property Rotation As Rotation
        Public Overridable Property Scale As Double
        Public Overridable Property Flip As Boolean
        Public Overridable Property Model As Model
        Public Sub New()
            Scale = 1
            ViewSize = New Size(Double.NaN, Double.NaN)
        End Sub
    End Class
End Namespace
