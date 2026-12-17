Imports System.Windows
Imports DevExpress.Xpf.WindowsUI

Namespace ControlsDemo.Modules.Views
    ''' <summary>
    ''' Interaction logic for TileNavDetailsView.xaml
    ''' </summary>
    Public Partial Class TileNavDetailsView
        Inherits NavigationPage
        Public Shared ReadOnly TitleProperty As DependencyProperty = DependencyProperty.Register("Title", GetType(String), GetType(TileNavDetailsView), Nothing)
        Public Sub New()
            InitializeComponent()
        End Sub
        Protected Overrides Sub OnNavigatedTo(e As DevExpress.Xpf.WindowsUI.Navigation.NavigationEventArgs)
            MyBase.OnNavigatedTo(e)
            Title = String.Format("{0} Details", e.Parameter)
            DataContext = e.Parameter
        End Sub
        Public Property Title As String
            Get
                Return CStr(GetValue(TitleProperty))
            End Get
            Set(value As String)
                SetValue(TitleProperty, value)
            End Set
        End Property
    End Class
End Namespace
