Imports System
Imports System.Windows
Imports DevExpress.Xpf.Editors

Namespace EditorsDemo
    ''' <summary>
    ''' Interaction logic for AutoFilterRow.xaml
    ''' </summary>
    Public Partial Class DateTimeMaskEdit
        Inherits EditorsDemoModule
        Public Sub New()
            InitializeComponent()
            InitValueTypeSamples()
            AddHandler Loaded, New RoutedEventHandler(AddressOf DateTimeMaskEdit_Loaded)
        End Sub
        Private Sub InitValueTypeSamples()
            dateTimeOffset.EditValue = New DateTimeOffset(2009, 2, 9, 3, 14, 48, TimeSpan.FromHours(-5))
            ' With TimeZone set, the editor shows and edits the value in that zone; the offset follows the zone and is read-only.
            timeZone.TimeZone = FindTimeZone("Tokyo Standard Time")
            timeZone.EditValue = New DateTimeOffset(2009, 2, 9, 3, 14, 48, TimeSpan.Zero)
#If NET
            dateOnly.MaskType = MaskType.DateOnly
            dateOnly.Mask = "D"
            dateOnly.EditValue = New DateOnly(2009, 2, 9)
            timeOnly.MaskType = MaskType.TimeOnly
            timeOnly.Mask = "T"
            timeOnly.EditValue = New TimeOnly(3, 14, 48)
#Else
            dateOnlyTimeOnlyPanel.Visibility = Visibility.Collapsed;
#End If
        End Sub
        Private Shared Function FindTimeZone(id As String) As TimeZoneInfo
            Try
                Return TimeZoneInfo.FindSystemTimeZoneById(id)
            Catch __unusedTimeZoneNotFoundException1__ As TimeZoneNotFoundException
                Return TimeZoneInfo.Utc
            End Try
        End Function
        Private Sub DateTimeMaskEdit_Loaded(sender As Object, e As RoutedEventArgs)
            full.Focus()
        End Sub
        Private Sub EditorGotFocus(sender As Object, e As RoutedEventArgs)
            mask.FocusedEditor = TryCast(sender, TextEdit)
        End Sub
    End Class
End Namespace
