Imports System
Imports System.ComponentModel
Imports System.Threading
Imports System.Windows
Imports System.Windows.Media
Imports System.Windows.Threading
Imports DevExpress.Xpf.Bars
Imports DevExpress.Xpf.Editors
Imports DevExpress.Xpf.Editors.Settings

Namespace EditorsDemo
    ''' <summary>
    ''' Interaction logic for FontEdit.xaml
    ''' </summary>
    Public Partial Class FontEditModule
        Inherits EditorsDemoModule
        Private selectedColorField As Color = Colors.Black
        Private Property SelectedColor As Color
            Get
                Return selectedColorField
            End Get
            Set(value As Color)
                selectedColorField = value
                If richControl IsNot Nothing Then richControl.TextColor = value
            End Set
        End Property
        Public Sub New()
            InitializeComponent()
            AddHandler Loaded, AddressOf OnLoaded
            richControl.Text = "The DXEditors Library offers a collection of advanced data editors available for use within data entry forms, option editors and data-aware controls. Our editors provide seamless integration with the rest of our product line, including the data grid and toolbar-menu controls. When it comes to data input and representation, the DevExpress Data Editors Library is unmatched in providing the same level of customization and flexibility."
        End Sub
        <DefaultValue(False)>
        Private Property IsInUpdate As Boolean
        Private Sub OnLoaded(sender As Object, e As RoutedEventArgs)
            CType(eFontSize.EditSettings, ComboBoxEditSettings).ItemsSource = FontSizes.Sizes
            UpdateBarsValues()
            richControl.Focus()
        End Sub
        Private Sub eFontFamily_EditValueChanged(sender As Object, e As RoutedEventArgs)
            If IsInUpdate Then Return
            richControl.TextFontFamily = eFontFamily.EditValue
            FocusRichControl()
        End Sub
        Private Sub eFontSize_EditValueChanged(sender As Object, e As RoutedEventArgs)
            If IsInUpdate Then Return
            richControl.TextFontSize = eFontSize.EditValue
            FocusRichControl()
        End Sub
        Private Sub richControl_SelectionChanged(sender As Object, e As RoutedEventArgs)
            UpdateBarsValues()
        End Sub
        Private Sub UpdateBarsValues()
            IsInUpdate = True
            eFontFamily.EditValue = richControl.TextFontFamily
            eFontSize.EditValue = richControl.TextFontSize
            Dim textAlignment As TextAlignment = richControl.GetTextAlignment()
            bLeft.IsChecked = Equals(textAlignment, TextAlignment.Left)
            bCenter.IsChecked = Equals(textAlignment, TextAlignment.Center)
            bRight.IsChecked = Equals(textAlignment, TextAlignment.Right)
            bBold.IsChecked = richControl.TextIsBold
            bItalic.IsChecked = richControl.TextIsItalic
            bUnderline.IsChecked = richControl.TextIsUnderline
            IsInUpdate = False
        End Sub
        Private Sub FocusRichControl()
            richControl.Dispatcher.BeginInvoke(DispatcherPriority.Normal, New ThreadStart(Sub() richControl.Focus()))
        End Sub

        Private Sub fontColorChooser_ColorChanged(sender As Object, e As EventArgs)
            If IsInUpdate Then Return
            SelectedColor = CType(sender, ColorChooser).Color
            FocusRichControl()
        End Sub

        Private Sub bBold_ItemClick(sender As Object, e As ItemClickEventArgs)
            If IsInUpdate Then Return
            richControl.TextIsBold = CBool(bBold.IsChecked)
            FocusRichControl()
        End Sub

        Private Sub bItalic_ItemClick(sender As Object, e As ItemClickEventArgs)
            If IsInUpdate Then Return
            richControl.TextIsItalic = CBool(bItalic.IsChecked)
            FocusRichControl()
        End Sub

        Private Sub bUnderline_ItemClick(sender As Object, e As ItemClickEventArgs)
            If IsInUpdate Then Return
            richControl.TextIsUnderline = CBool(bUnderline.IsChecked)
            FocusRichControl()
        End Sub

        Private Sub bLeft_CheckedChanged(sender As Object, e As ItemClickEventArgs)
            If IsInUpdate OrElse richControl Is Nothing Then Return
            If CType(sender, BarCheckItem).IsChecked Then richControl.ToggleTextAlignmentLeft()
            FocusRichControl()
        End Sub

        Private Sub bCenter_CheckedChanged(sender As Object, e As ItemClickEventArgs)
            If IsInUpdate OrElse richControl Is Nothing Then Return
            If CType(sender, BarCheckItem).IsChecked Then richControl.ToggleTextAlignmentCenter()
            FocusRichControl()
        End Sub

        Private Sub bRight_CheckedChanged(sender As Object, e As ItemClickEventArgs)
            If IsInUpdate OrElse richControl Is Nothing Then Return
            If CType(sender, BarCheckItem).IsChecked Then richControl.ToggleTextAlignmentRight()
            FocusRichControl()
        End Sub

        Private Sub bFontColor_ItemClick(sender As Object, e As ItemClickEventArgs)
            If IsInUpdate Then Return
            richControl.TextColor = SelectedColor
            FocusRichControl()
        End Sub
    End Class
End Namespace
