Imports System.Windows.Media
Imports DevExpress.IconLibrary
Imports DevExpress.Xpf.Core

Namespace PropertyGridDemo
    Public Module ImageHelper
        Public Function GetProductImage(category As String) As ImageSource
            Select Case category
                Case "Beverages"
                    Return GetIcon("tea")
                Case "Condiments"
                    Return GetIcon("salt", IconPalette.Neutral)
                Case "Confections"
                    Return GetIcon("cake")
                Case "DairyProducts"
                    Return GetIcon("cheese")
                Case "GrainsCereals"
                    Return GetIcon("corn")
                Case "MeatPoultry"
                    Return GetIcon("meat")
                Case "Produce"
                    Return GetIcon("apple")
                Case "Seafood"
                    Return GetIcon("fish")
                Case Else
                    Return Nothing
            End Select
        End Function
        Private Function GetIcon(icon As String, Optional palette As IconPalette = IconPalette.Default) As ImageSource
            Return DXImageExtension.CreateImageSource(icon, palette:=palette, size:=IconSize.Size16)
        End Function
    End Module
End Namespace
