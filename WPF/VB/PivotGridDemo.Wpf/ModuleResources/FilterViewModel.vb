Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports DevExpress.Data.Filtering
Imports DevExpress.DemoData
Imports DevExpress.DemoData.Models
Imports DevExpress.Mvvm.DataAnnotations

Namespace PivotGridDemo
    Public Class FilterViewModel
        Private inFilterSync As Boolean

        Public Sub New()
            Dim dates = SalesPersons.[Select](Function(x) x.OrderDate.Value.Date).OrderBy(Function(x) x)
            StartDate = CSharpImpl.__Assign(SelectionStart, dates.FirstOrDefault())
            EndDate = CSharpImpl.__Assign(SelectionEnd, dates.LastOrDefault())
        End Sub

        Public Overridable Property EndDate As Date
        <BindableProperty(True, OnPropertyChangedMethodName:="UpdateSelection")>
        Public Overridable Property FilterCriteria As CriteriaOperator
        Public ReadOnly Property SalesPersons As IList(Of SalesPerson)
            Get
                Return NWindDataProvider.SalesPersons
            End Get
        End Property
        <BindableProperty(True, OnPropertyChangedMethodName:="UpdateFilter")>
        Public Overridable Property SelectionEnd As Date
        <BindableProperty(True, OnPropertyChangedMethodName:="UpdateFilter")>
        Public Overridable Property SelectionStart As Date
        Public Overridable Property StartDate As Date

        Protected Sub UpdateFilter()
            If inFilterSync Then Return
            Dim str1 = GetCriteria(SelectionStart, True)
            Dim str2 = GetCriteria(SelectionEnd, False)
            inFilterSync = True
            If Not String.IsNullOrEmpty(str1) AndAlso Not String.IsNullOrEmpty(str2) Then
                FilterCriteria = CriteriaOperator.Parse(str1 & " And " & str2)
            Else
                FilterCriteria = CriteriaOperator.Parse(str1 & str2)
            End If
            inFilterSync = False
        End Sub

        Protected Sub UpdateSelection()
            If inFilterSync Then Return
            inFilterSync = True
            SelectionStart = GetDateTimeValue(GetBinaryOperatorAgrument(FilterCriteria, BinaryOperatorType.GreaterOrEqual), StartDate)
            SelectionEnd = GetDateTimeValue(GetBinaryOperatorAgrument(FilterCriteria, BinaryOperatorType.LessOrEqual), EndDate)
            inFilterSync = False
        End Sub

        Private Function GetBinaryOperatorAgrument(criteria As CriteriaOperator, type As BinaryOperatorType) As OperandValue
            Dim group As GroupOperator = TryCast(criteria, GroupOperator)
            If ReferenceEquals(Nothing, group) Then Return Nothing
            Dim op As BinaryOperator = group.Operands.OfType(Of BinaryOperator)().Where(Function(bin) CheckBinaryOperator(bin, type)).FirstOrDefault()
            Return If(ReferenceEquals(Nothing, op), Nothing, TryCast(op.RightOperand, OperandValue))
        End Function
        Private Function CheckBinaryOperator(binaryOperator As BinaryOperator, type As BinaryOperatorType) As Boolean
            Return Equals(binaryOperator.OperatorType, type) AndAlso IsOperandProperty(binaryOperator.LeftOperand, "fieldOrderDate")
        End Function

        Private Function GetDateTimeValue(criteria As OperandValue, defaultValue As Date) As Date
            Dim dateTime = If(ReferenceEquals(Nothing, criteria), Nothing, CType(criteria.Value, Date?))
            Return If(dateTime.HasValue, dateTime.Value, defaultValue)
        End Function

        Private Function IsOperandProperty(criteria As CriteriaOperator, fieldName As String) As Boolean
            Dim [property] As OperandProperty = TryCast(criteria, OperandProperty)
            Return Not ReferenceEquals(Nothing, [property]) AndAlso Equals([property].PropertyName, fieldName)
        End Function

        Private Function GetCriteria([date] As Date, isGreater As Boolean) As String
            Return String.Format("{0} {1} #{2}#", "fieldOrderDate", If(isGreater, ">=", "<"), Convert.ToString([date], CultureInfo.InvariantCulture))
        End Function

        Private Class CSharpImpl
            <Obsolete("Please refactor calling code to use normal Visual Basic assignment")>
            Shared Function __Assign(Of T)(ByRef target As T, value As T) As T
                target = value
                Return value
            End Function
        End Class
    End Class
End Namespace
