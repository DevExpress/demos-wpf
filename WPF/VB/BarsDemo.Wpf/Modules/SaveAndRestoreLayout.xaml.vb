Imports System.IO
Imports System.Reflection
Imports System.Windows
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.Core.Serialization

Namespace BarsDemo
    Public Partial Class SaveAndRestoreLayout
        Inherits BarsDemoModule
        Private wManager As IWorkspaceManager
        Public Sub New()
            InitializeComponent()
            AddHandler Loaded, AddressOf OnLoaded
            DXSerializer.SetSerializationID(barManager, "BarManager")
            isolatedStorageSettingsGroup.Visibility = Visibility.Collapsed
            wManager = WorkspaceManager.GetWorkspaceManager(barManager)
            wManager.TransitionEffect = TransitionEffect.Ripple
        End Sub

        Private Sub OnLoaded(sender As Object, e As RoutedEventArgs)
            loadLocalStorageButton.IsEnabled = False
        End Sub

        Protected Overridable Sub ShowMessageBox(message As String)
            MessageBox.Show(message, "Layout", MessageBoxButton.OK, MessageBoxImage.Information)
        End Sub
        Protected Overridable Sub serializeButton_Click(sender As Object, e As RoutedEventArgs)
            stream = New MemoryStream()
            barManager.SaveLayoutToStream(stream)
            ShowMessageBox("Layout has been saved")
            deserializeButton.IsEnabled = stream.Length > 0
        End Sub
        Protected Overridable Sub deserializeButton_Click(sender As Object, e As RoutedEventArgs)
            If stream Is Nothing Then Return
            Dim memoryStream As MemoryStream = New MemoryStream()
            stream.Seek(0, SeekOrigin.Begin)
            stream.CopyTo(memoryStream)
            stream.Seek(0, SeekOrigin.Begin)
            RestoreLayout("UserSaved", stream)
            stream.Dispose()
            stream = memoryStream
        End Sub
        Private Sub RestoreLayout(name As String, file As Stream)
            If useWManagerCheck.IsChecked.HasValue AndAlso useWManagerCheck.IsChecked.Value Then
                If transitionComboBox.SelectedItem IsNot Nothing Then wManager.TransitionEffect = CType(transitionComboBox.SelectedItem, TransitionEffect)
                wManager.LoadWorkspace(name, file)
                wManager.ApplyWorkspace(name)
            Else
                barManager.RestoreLayoutFromStream(file)
                ShowMessageBox("Layout has been restored")
            End If
        End Sub
        Protected Overridable Sub loadSampleLayoutButton_Click(sender As Object, e As RoutedEventArgs)
            Dim thisExe As Assembly = Assembly.GetExecutingAssembly()
            Dim name As String = String.Format("BarsDemo.Layouts.{0}.xml", layoutSampleName.SelectedItem.ToString().ToLower())
            Dim file = thisExe.GetManifestResourceStream(name)
            RestoreLayout(name, file)
        End Sub
        Protected Overridable Sub saveLocalStorageButton_Click(sender As Object, e As RoutedEventArgs)
        End Sub
        Protected Overridable Sub loadLocalStorageButton_Click(sender As Object, e As RoutedEventArgs)
        End Sub

        Private stream As Stream

        Private Sub transitionComboBox_SelectedIndexChanged(sender As Object, e As RoutedEventArgs)
            If barManager IsNot Nothing Then
                Dim wm = WorkspaceManager.GetWorkspaceManager(barManager)
                If wm IsNot Nothing Then wm.TransitionEffect = CType(transitionComboBox.SelectedItem, TransitionEffect)
            End If
        End Sub
    End Class
End Namespace
