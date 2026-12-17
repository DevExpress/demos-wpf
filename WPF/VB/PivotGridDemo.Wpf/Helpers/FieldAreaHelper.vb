Imports System
Imports System.Windows
Imports DevExpress.Xpf.PivotGrid

Namespace PivotGridDemo
    'This helper is used in many modules. May be this should be available out of the box.
    Public Class FieldAreaHelper
        Inherits DependencyObject
        Public Shared ReadOnly FixAreasProperty As DependencyProperty

        Shared Sub New()
            FixAreasProperty = DependencyProperty.RegisterAttached("FixAreas", GetType(Boolean), GetType(FieldAreaHelper), New PropertyMetadata(AddressOf OnFixAreasPropertyChanged))
        End Sub

        Public Shared Function GetFixAreas(element As DependencyObject) As Boolean
            If Not (TypeOf element Is PivotGridControl) Then Throw New ArgumentNullException("element")
            Return CType(element, PivotGridControl).GetValue(FixAreasProperty)
        End Function

        Public Shared Sub SetFixAreas(element As DependencyObject, value As Boolean)
            If Not (TypeOf element Is PivotGridControl) Then Throw New ArgumentNullException("element")
            element.SetValue(FixAreasProperty, value)
        End Sub

        Private Shared Sub OnFixAreasPropertyChanged(d As DependencyObject, e As DependencyPropertyChangedEventArgs)
            Dim pivot As PivotGridControl = TryCast(d, PivotGridControl)
            If pivot Is Nothing Then Return
            AddHandler pivot.FieldAreaChanging, AddressOf OnPivotFieldAreaChanging
        End Sub

        Private Shared Sub OnPivotFieldAreaChanging(sender As Object, e As PivotFieldAreaChangingEventArgs)
            Dim field = e.Field
            If field Is Nothing OrElse Not (TypeOf field.Parent Is PivotGridControl) OrElse Not Equals(CType(field.Parent, PivotGridControl).OlapConnectionString, Nothing) OrElse Not (TypeOf field.DataBinding Is DataSourceColumnBinding) Then Return
            If field.Area = FieldArea.DataArea Then
                If e.NewArea <> FieldArea.DataArea Then e.Allow = False
            Else
                If e.NewArea = FieldArea.DataArea Then e.Allow = False
            End If
        End Sub
    End Class
End Namespace
