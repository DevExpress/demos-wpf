Imports System.Linq
Imports System.Windows
Imports System.Windows.Controls
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.Editors

Namespace EditorsDemo
    ''' <summary>
    ''' Interaction logic for PasswordStrengthControl.xaml
    ''' </summary>
    Public Partial Class PasswordStrengthControl
        Inherits UserControl
        Public Shared ReadOnly PasswordStrengthProperty As DependencyProperty
        Public Shared ReadOnly IsValidPasswordProperty As DependencyProperty
        Shared Sub New()
            Dim ownerType = GetType(PasswordStrengthControl)
            PasswordStrengthProperty = DependencyProperty.Register("PasswordStrength", GetType(PasswordStrength), ownerType, New PropertyMetadata(PasswordStrength.Weak, AddressOf PasswordStrengthPropertyChanged))
            IsValidPasswordProperty = DependencyProperty.Register("IsValidPassword", GetType(Boolean), ownerType, New PropertyMetadata(False, AddressOf PasswordStrengthPropertyChanged))
        End Sub
        Private Shared Sub PasswordStrengthPropertyChanged(d As DependencyObject, e As DependencyPropertyChangedEventArgs)
            CType(d, PasswordStrengthControl).PasswordStrengthChanged()
        End Sub
        Private Shared Sub IsValidPasswordPropertyChanged(d As DependencyObject, e As DependencyPropertyChangedEventArgs)
            CType(d, PasswordStrengthControl).IsValidPasswordChanged()
        End Sub

        Private Property EnabledTemplate As DataTemplate
        Private Property DisabledTemplate As DataTemplate
        Private Property EmptyTemplate As DataTemplate
        Public Property PasswordStrength As PasswordStrength
            Get
                Return GetValue(PasswordStrengthProperty)
            End Get
            Set(value As PasswordStrength)
                SetValue(PasswordStrengthProperty, value)
            End Set
        End Property
        Public Property IsValidPassword As Boolean
            Get
                Return GetValue(IsValidPasswordProperty)
            End Get
            Set(value As Boolean)
                SetValue(IsValidPasswordProperty, value)
            End Set
        End Property

        Public Sub New()
            InitializeComponent()
            AddHandler Loaded, AddressOf PasswordStrengthControl_Loaded
        End Sub
        Private Sub PasswordStrengthControl_Loaded(sender As Object, e As RoutedEventArgs)
            EnabledTemplate = TryCast(ResourceHelper.FindResource(Me, "enabled"), DataTemplate)
            DisabledTemplate = TryCast(ResourceHelper.FindResource(Me, "disabled"), DataTemplate)
            EmptyTemplate = TryCast(ResourceHelper.FindResource(Me, "empty"), DataTemplate)
            Update()
        End Sub
        Private Sub PasswordStrengthChanged()
            Update()
        End Sub
        Private Sub IsValidPasswordChanged()
            Update()
        End Sub
        Private Sub Update()
            Dim enabled = If(IsValidPassword, EnabledTemplate, DisabledTemplate)
            Dim contentPresenters = panel.Children.OfType(Of ContentPresenter)().ToArray()
            For i = 0 To 3
                contentPresenters(i).ContentTemplate = If(i < PasswordStrength + 1, enabled, EmptyTemplate)
            Next
        End Sub
    End Class
End Namespace
