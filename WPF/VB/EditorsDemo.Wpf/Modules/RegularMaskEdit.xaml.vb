Imports System.Windows
Imports DevExpress.Xpf.Editors

Namespace EditorsDemo
    ''' <summary>
    ''' Interaction logic for AutoFilterRow.xaml
    ''' </summary>
    Public Partial Class RegularMaskEdit
        Inherits EditorsDemoModule
        Public Sub New()
            InitializeComponent()
            AddHandler Loaded, New RoutedEventHandler(AddressOf RegularMaskEdit_Loaded)
        End Sub
        Private Sub RegularMaskEdit_Loaded(sender As Object, e As RoutedEventArgs)
            editor.Focus()
        End Sub
        Private Sub EditorGotFocus(sender As Object, e As RoutedEventArgs)
            mask.FocusedEditor = TryCast(sender, TextEdit)
        End Sub

    End Class
End Namespace
