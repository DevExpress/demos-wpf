Imports System
Imports System.Linq
Imports System.Windows
Imports System.Windows.Controls
Imports DevExpress.Xpf.Bars
Imports DevExpress.Xpf.PivotGrid

Namespace PivotGridDemo
    'TODO It is impossible to guess that you can click unbound field value without looking into the code.
    'Replacing button in value template with HyperlinkgEdit broke context menu. Some investigation needed.
    Public Partial Class CalculatedFields
        Inherits PivotGridDemoModule
        Public Sub New()
            InitializeComponent()
            MainWindow.CommonRibbon.ExportPivotGrid = pivotGrid
        End Sub
        Private Sub PivotGridDemoModule_Loaded(sender As Object, e As RoutedEventArgs)
            pivotGrid.BestFit(True, False)
            teBonusName.Text = GetUniqueFieldName()
        End Sub
        Private Function GetNewInvisibleBonusField() As PivotGridField
            Dim newBonusField As PivotGridField = New PivotGridField(String.Empty, FieldArea.DataArea) With {
                .ValueTemplate = CType(Resources("UnboundFieldTemplate"), DataTemplate),
                .Name = GetUniqueFieldName(),
                .Caption = teBonusName.Text,
                .Visible = False,
                .DataBinding = New ExpressionDataBinding(beExpression.Text)
            }
            Return newBonusField
        End Function
        Private Function GetUniqueFieldName() As String
            Dim fieldName = "NewBonus"
            Dim uniqueId As Integer = Enumerable.Range(0, Integer.MaxValue).First(Function(i) Not pivotGrid.Fields.[Select](Function(x) x.Name).Contains(fieldName & i.ToString()))
            Return fieldName & uniqueId.ToString()
        End Function
        Private Sub beExpression_Click(sender As Object, e As RoutedEventArgs)
            Dim newBonus As PivotGridField = GetNewInvisibleBonusField()
            pivotGrid.Fields.Add(newBonus)
            pivotGrid.ShowUnboundExpressionEditor(newBonus)
            beExpression.Text = CType(newBonus.DataBinding, ExpressionDataBinding).Expression
            pivotGrid.Fields.Remove(newBonus)
        End Sub
        Private Sub btnAddField_Click(sender As Object, e As RoutedEventArgs)
            Dim newBonus As PivotGridField = GetNewInvisibleBonusField()
            newBonus.Visible = True
            pivotGrid.Fields.Add(newBonus)
            teBonusName.Text = GetUniqueFieldName()
            beExpression.Text = String.Empty
        End Sub
        Private Sub teBonusName_EditValueChanging(sender As Object, e As DevExpress.Xpf.Editors.EditValueChangingEventArgs)
            btnAddField.IsEnabled = Not String.IsNullOrEmpty(TryCast(e.NewValue, String))
        End Sub
        Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
            Dim fieldValue As FieldValueElementData = TryCast(CType(sender, Control).DataContext, FieldValueElementData)
            If fieldValue IsNot Nothing AndAlso fieldValue.Field IsNot Nothing Then pivotGrid.ShowUnboundExpressionEditor(fieldValue.Field)
        End Sub
        Private Sub removeBonus_ItemClick(sender As Object, e As ItemClickEventArgs)
            Dim fieldValue As FieldValueElementData = TryCast(CType(sender, BarButtonItem).Tag, FieldValueElementData)
            If fieldValue IsNot Nothing AndAlso fieldValue.Field IsNot Nothing Then pivotGrid.Fields.Remove(fieldValue.Field)
        End Sub
    End Class
End Namespace
