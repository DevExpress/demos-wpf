Imports System
Imports System.Collections.Generic
Imports System.Windows
Imports System.Windows.Controls
Imports DevExpress.Xpf.Editors
Imports EditorsDemo.ModuleResources

Namespace EditorsDemo
    Public Partial Class MaskPropertiesEdit
        Inherits UserControl
        Public Shared ReadOnly FocusedEditorProperty As DependencyProperty
        Public Shared ReadOnly SelectedCardInfoProperty As DependencyProperty
        Shared Sub New()
            FocusedEditorProperty = DependencyProperty.Register(NameOf(MaskPropertiesEdit.FocusedEditor), GetType(TextEdit), GetType(MaskPropertiesEdit), New PropertyMetadata(Nothing, Sub(d, e) CType(d, MaskPropertiesEdit).UpdateMask()))
            SelectedCardInfoProperty = DependencyProperty.Register(NameOf(MaskPropertiesEdit.SelectedCardInfo), GetType(CardInfo), GetType(MaskPropertiesEdit), New PropertyMetadata(Nothing))
        End Sub
        Public Property FocusedEditor As TextEdit
            Get
                Return CType(GetValue(FocusedEditorProperty), TextEdit)
            End Get
            Set(value As TextEdit)
                SetValue(FocusedEditorProperty, value)
            End Set
        End Property

        Public Property SelectedCardInfo As CardInfo
            Get
                Return CType(GetValue(SelectedCardInfoProperty), CardInfo)
            End Get
            Set(value As CardInfo)
                SetValue(SelectedCardInfoProperty, value)
            End Set
        End Property
        Public Sub New()
            InitializeComponent()
            SetCustomMaskCases()
        End Sub
        Public Sub UpdateMask()
            UpdateVisibilities()
            If FocusedEditor Is Nothing Then
                cbAutoComplete.SelectedIndex = -1
                chIgnoreMaskBlank.IsChecked = False
                txtEditMask.EditValue = Nothing
                chBeep.IsChecked = False
                UpdateMaskTypes()
                txtPlaceHolder.EditValue = " "c
                cbSaveLiteral.IsChecked = False
                chShowPlaceHolders.IsChecked = False
                chUseMaskAsDisplayFormat.IsChecked = False
                chAllowNull.IsChecked = False
                Return
            End If
            cbAutoComplete.SelectedIndex = FocusedEditor.MaskAutoComplete
            chIgnoreMaskBlank.IsChecked = FocusedEditor.MaskIgnoreBlank
            txtEditMask.EditValue = FocusedEditor.Mask
            chBeep.IsChecked = FocusedEditor.MaskBeepOnError
            UpdateMaskTypes()
            txtPlaceHolder.EditValue = Convert.ToString(FocusedEditor.MaskPlaceHolder)
            cbSaveLiteral.IsChecked = FocusedEditor.MaskSaveLiteral
            chShowPlaceHolders.IsChecked = FocusedEditor.MaskShowPlaceHolders
            chUseMaskAsDisplayFormat.IsChecked = FocusedEditor.MaskUseAsDisplayFormat
            chAllowNull.IsChecked = FocusedEditor.AllowNullInput
        End Sub
        Private updatingMaskTypes As Boolean
        Private Sub UpdateMaskTypes()
            updatingMaskTypes = True
            Try
                Dim family = If(FocusedEditor IsNot Nothing, GetDateMaskFamily(FocusedEditor.MaskType), Nothing)
                If family Is Nothing Then
                    cbMaskType.ItemsSource = Nothing
                    Return
                End If
                cbMaskType.ItemsSource = {family.Value.ToString(), family.Value.ToString() & "AdvancingCaret"}
                cbMaskType.SelectedIndex = If(FocusedEditor.MaskType = family.Value, 0, 1)
            Finally
                updatingMaskTypes = False
            End Try
        End Sub
        Private Shared Function GetDateMaskFamily(maskType As MaskType) As MaskType?
            Select Case maskType
                Case MaskType.DateTime, MaskType.DateTimeAdvancingCaret
                    Return MaskType.DateTime
                Case MaskType.DateOnly, MaskType.DateOnlyAdvancingCaret
                    Return MaskType.DateOnly
                Case MaskType.TimeOnly, MaskType.TimeOnlyAdvancingCaret
                    Return MaskType.TimeOnly
                Case MaskType.DateTimeOffset, MaskType.DateTimeOffsetAdvancingCaret
                    Return MaskType.DateTimeOffset
                Case Else
                    Return Nothing
            End Select
        End Function
        Private Sub UpdateVisibilities()
            If FocusedEditor Is Nothing Then Return
            cbAutoComplete.Visibility = If(FocusedEditor.MaskType.Equals(MaskType.RegEx), Visibility.Visible, Visibility.Collapsed)
            lblAutoComplete.Visibility = If(FocusedEditor.MaskType.Equals(MaskType.RegEx), Visibility.Visible, Visibility.Collapsed)
            chIgnoreMaskBlank.Visibility = If(FocusedEditor.MaskType = MaskType.Simple OrElse FocusedEditor.MaskType = MaskType.Regular, Visibility.Visible, Visibility.Collapsed)

            cbCardType.Visibility = If(FocusedEditor.MaskType.Equals(MaskType.Custom), Visibility.Visible, Visibility.Collapsed)
            lblCardType.Visibility = If(FocusedEditor.MaskType.Equals(MaskType.Custom), Visibility.Visible, Visibility.Collapsed)
            lblEditValue.Visibility = If(FocusedEditor.MaskType.Equals(MaskType.Custom), Visibility.Collapsed, Visibility.Visible)
            lblEditMask.Visibility = If(FocusedEditor.MaskType.Equals(MaskType.Custom), Visibility.Collapsed, Visibility.Visible)
            txtEditValue.Visibility = If(FocusedEditor.MaskType.Equals(MaskType.Custom), Visibility.Collapsed, Visibility.Visible)
            txtEditMask.Visibility = If(FocusedEditor.MaskType.Equals(MaskType.Custom), Visibility.Collapsed, Visibility.Visible)
            Dim isDateMask = GetDateMaskFamily(FocusedEditor.MaskType) IsNot Nothing
            lblMaskType.Visibility = If(isDateMask, Visibility.Visible, Visibility.Collapsed)
            cbMaskType.Visibility = If(isDateMask, Visibility.Visible, Visibility.Collapsed)
            txtPlaceHolder.Visibility = If(FocusedEditor.MaskType = MaskType.Simple OrElse FocusedEditor.MaskType = MaskType.Regular OrElse FocusedEditor.MaskType.Equals(MaskType.RegEx), Visibility.Visible, Visibility.Collapsed)
            lblPlaceHolder.Visibility = If(FocusedEditor.MaskType = MaskType.Simple OrElse FocusedEditor.MaskType = MaskType.Regular OrElse FocusedEditor.MaskType.Equals(MaskType.RegEx), Visibility.Visible, Visibility.Collapsed)

            cbSaveLiteral.Visibility = If(FocusedEditor.MaskType = MaskType.Simple OrElse FocusedEditor.MaskType = MaskType.Regular, Visibility.Visible, Visibility.Collapsed)
            chShowPlaceHolders.Visibility = If(FocusedEditor.MaskType.Equals(MaskType.RegEx), Visibility.Visible, Visibility.Collapsed)
            chAllowNull.Visibility = If(isDateMask OrElse FocusedEditor.MaskType = MaskType.Numeric, Visibility.Visible, Visibility.Collapsed)
        End Sub
        Private Sub SetCustomMaskCases()
            cbCardType.ItemsSource = GetCardTypes()
            cbCardType.SelectedIndex = 0
        End Sub
        Private Sub cbAutoComplete_SelectedIndexChanged(sender As Object, e As RoutedEventArgs)
            If FocusedEditor Is Nothing Then Return
            FocusedEditor.MaskAutoComplete = CType([Enum].Parse(GetType(AutoCompleteType), CStr(CType(sender, ComboBoxEdit).SelectedItem), True), AutoCompleteType)
        End Sub
        Private Sub chIgnoreMaskBlank_EditValueChanged(sender As Object, e As RoutedEventArgs)
            If FocusedEditor Is Nothing Then Return
            FocusedEditor.MaskIgnoreBlank = chIgnoreMaskBlank.IsChecked.Value
        End Sub
        Private Sub txtEditMask_LostFocus(sender As Object, e As RoutedEventArgs)
            If FocusedEditor Is Nothing Then Return
            Dim maskBackup = FocusedEditor.Mask
            Try
                FocusedEditor.Mask = CStr(txtEditMask.EditValue)
            Catch
                MessageBox.Show("Invalid mask", "Error")
                FocusedEditor.Mask = maskBackup
                CType(sender, TextEdit).EditValue = maskBackup
            End Try
        End Sub
        Private Sub chBeep_EditValueChanged(sender As Object, e As RoutedEventArgs)
            If FocusedEditor Is Nothing Then Return
            FocusedEditor.MaskBeepOnError = chBeep.IsChecked.Value
        End Sub
        Private Sub cbMaskType_SelectedIndexChanged(sender As Object, e As RoutedEventArgs)
            Dim maskType As String = Nothing
            If FocusedEditor Is Nothing OrElse updatingMaskTypes OrElse Not (CSharpImpl.__Assign(maskType, TryCast(cbMaskType.SelectedItem, String)) IsNot Nothing) Then Return
            FocusedEditor.MaskType = CType([Enum].Parse(GetType(MaskType), maskType, True), MaskType)
        End Sub
        Private Sub txtPlaceHolder_EditValueChanged(sender As Object, e As RoutedEventArgs)
            If FocusedEditor Is Nothing Then Return
            FocusedEditor.MaskPlaceHolder = If(String.IsNullOrEmpty(CStr(txtPlaceHolder.EditValue)), " "c, Convert.ToChar(txtPlaceHolder.EditValue))
        End Sub
        Private Sub cbSaveLiteral_EditValueChanged(sender As Object, e As RoutedEventArgs)
            If FocusedEditor Is Nothing Then Return
            FocusedEditor.MaskSaveLiteral = cbSaveLiteral.IsChecked.Value
        End Sub
        Private Sub chShowPlaceHolders_EditValueChanged(sender As Object, e As RoutedEventArgs)
            If FocusedEditor Is Nothing Then Return
            FocusedEditor.MaskShowPlaceHolders = chShowPlaceHolders.IsChecked.Value
        End Sub
        Private Sub chUseMaskAsDisplayFormat_EditValueChanged(sender As Object, e As RoutedEventArgs)
            If FocusedEditor Is Nothing Then Return
            FocusedEditor.MaskUseAsDisplayFormat = chUseMaskAsDisplayFormat.IsChecked.Value
        End Sub
        Private Sub chAllowNull_EditValueChanged(sender As Object, e As RoutedEventArgs)
            If FocusedEditor Is Nothing Then Return
            FocusedEditor.AllowNullInput = chAllowNull.IsChecked.Value
        End Sub
        Private Sub OncbCardType_SelectedIndexChanged(sender As Object, e As RoutedEventArgs)
            FocusedEditor?.Clear()
            SelectedCardInfo = CType(cbCardType.SelectedItem, CardInfo)
            FocusedEditor?.Focus()
        End Sub
        Private Function GetCardTypes() As List(Of CardInfo)
            Dim list = New List(Of CardInfo)()
            list.Add(New CardInfo("Visa/MC", "XXXX XXXX XXXX XXXX"))
            list.Add(New CardInfo("Amex", "XXXX XXXXXX XXXXX"))
            list.Add(New CardInfo("DX Bank", "XXX XXX XXX XXX XX"))
            Return list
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
