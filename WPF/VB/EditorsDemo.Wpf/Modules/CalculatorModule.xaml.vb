Imports System.Collections.Generic
Imports System.Windows
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.Core.Native
Imports DevExpress.Xpf.Editors

Namespace EditorsDemo
    ''' <summary>
    ''' Interaction logic for CalculatorModule.xaml
    ''' </summary>
    Public Partial Class CalculatorModule
        Inherits EditorsDemoModule
        Public Sub New()
            InitializeComponent()
        End Sub
        Private Sub CalculatorCustomErrorText(sender As Object, e As CalculatorCustomErrorTextEventArgs)
            If cbCustomErrorText.IsChecked = True Then e.ErrorText += " !!!"
        End Sub
        Private Sub ShowCalculatorWindow(sender As Object, e As RoutedEventArgs)
            Dim calculator As Calculator = New Calculator() With {
                .ShowBorder = False
            }
            Call New ThemedWindow() With {
                .Owner = WindowShowHelper.GetOwner(editor),
                .Content = calculator,
                .SizeToContent = SizeToContent.WidthAndHeight,
                .Title = "Calculator",
                .WindowStartupLocation = WindowStartupLocation.CenterOwner
            }.ShowDialog()
            calculator.Focus()
        End Sub
        Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
            calculator.ClearHistory()
        End Sub
    End Class

#Region "Move to Utils"
    Public Class ObjectList
        Inherits List(Of Object)
    End Class
#End Region
End Namespace
