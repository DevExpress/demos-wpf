Imports System.Windows
Imports System.Windows.Controls
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.Core.Native
Imports DevExpress.Xpf.Editors

Namespace LayoutControlDemo
    <TemplatePart(Name:=ThicknessMemberEdit.EditorElementName, Type:=GetType(ComboBoxEdit))>
    Public Class ThicknessMemberEdit
        Inherits Control

        Private _EditorElement As DevExpress.Xpf.Editors.ComboBoxEdit
#Region "Dependency Properties"

        Public Shared ReadOnly ThicknessProperty As DependencyProperty = DependencyProperty.Register("Thickness", GetType(Thickness), GetType(ThicknessMemberEdit), New PropertyMetadata(New PropertyChangedCallback(AddressOf OnThicknessChanged)))

        Private Shared Sub OnThicknessChanged(o As DependencyObject, e As DependencyPropertyChangedEventArgs)
            CType(o, ThicknessMemberEdit).OnThicknessChanged()
        End Sub

#End Region

        Private _Side As Side

        Public Sub New()
            DefaultStyleKey = GetType(ThicknessMemberEdit)
        End Sub

        Public Property Side As Side
            Get
                Return _Side
            End Get
            Set(value As Side)
                If Side.Equals(value) Then Return
                _Side = value
                UpdateSelectedItem()
            End Set
        End Property
        Public Property Thickness As Thickness
            Get
                Return GetValue(ThicknessProperty)
            End Get
            Set(value As Thickness)
                SetValue(ThicknessProperty, value)
            End Set
        End Property

#Region "Template"

        Friend Const EditorElementName As String = "EditorElement"

        Public Overrides Sub OnApplyTemplate()
            If EditorElement IsNot Nothing Then RemoveHandler EditorElement.SelectedIndexChanged, AddressOf OnEditorElementSelectedIndexChanged
            MyBase.OnApplyTemplate()
            EditorElement = TryCast(GetTemplateChild(EditorElementName), ComboBoxEdit)
            If EditorElement IsNot Nothing Then AddHandler EditorElement.SelectedIndexChanged, AddressOf OnEditorElementSelectedIndexChanged
            UpdateSelectedItem()
        End Sub

        Protected Property EditorElement As ComboBoxEdit
            Get
                Return _EditorElement
            End Get
            Private Set(value As ComboBoxEdit)
                _EditorElement = value
            End Set
        End Property

        Private Sub OnEditorElementSelectedIndexChanged(sender As Object, e As RoutedEventArgs)
            OnSelectionChanged()
        End Sub

#End Region

        Protected Overridable Sub OnSelectionChanged()
            UpdateThickness()
        End Sub
        Protected Overridable Sub OnThicknessChanged()
            UpdateSelectedItem()
        End Sub
        Protected Sub UpdateSelectedItem()
            If EditorElement IsNot Nothing Then EditorElement.SelectedItem = Thickness.GetValue(Side)
        End Sub
        Protected Sub UpdateThickness()
            If EditorElement IsNot Nothing Then Thickness = Thickness.ChangeValue(Side, CDbl(EditorElement.SelectedItem))
        End Sub
    End Class

    Public Class ThicknessEdit
        Inherits Control
#Region "Dependency Properties"

        Public Shared ReadOnly ValueProperty As DependencyProperty = DependencyProperty.Register("Value", GetType(Thickness), GetType(ThicknessEdit), Nothing)

#End Region

        Public Sub New()
            DefaultStyleKey = GetType(ThicknessEdit)
        End Sub

        Public Property Value As Thickness
            Get
                Return GetValue(ValueProperty)
            End Get
            Set(value As Thickness)
                SetValue(ValueProperty, value)
            End Set
        End Property
    End Class
End Namespace
