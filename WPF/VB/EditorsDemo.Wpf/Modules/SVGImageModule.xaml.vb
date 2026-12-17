Imports DevExpress.Mvvm.DataAnnotations
Imports DevExpress.Xpf.Editors
Imports System.Windows

Namespace EditorsDemo
    Public Partial Class SVGImageModule
        Public Sub New()
            MetadataLocator.Default = MetadataLocator.Create().AddMetadata(Of HorizontalAlignmentMetadata)()
            InitializeComponent()
        End Sub

        Private Sub cmbGlyphSizesEditValueChanged(sender As Object, e As EditValueChangedEventArgs)
            editor.EditValue = 1
        End Sub
    End Class
    Public Class HorizontalAlignmentMetadata
        Public Shared Sub BuildMetadata(builder As EnumMetadataBuilder(Of HorizontalAlignment))
            builder.Member(HorizontalAlignment.Left).Icon("text_align_left").IconPalette("Neutral")
            builder.Member(HorizontalAlignment.Center).Icon("text_align_center").IconPalette("Neutral")
            builder.Member(HorizontalAlignment.Right).Icon("text_align_right").IconPalette("Neutral")
            builder.Member(HorizontalAlignment.Stretch).Icon("text_align_justify").IconPalette("Neutral")
        End Sub
    End Class
End Namespace
