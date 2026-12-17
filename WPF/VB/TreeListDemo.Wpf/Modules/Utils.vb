Imports System.Windows.Media
Imports DevExpress.IconLibrary
Imports DevExpress.Xpf.Core

Namespace TreeListDemo
    Public Module ImageHelper
        Public Function GetImage(icon As String, Optional palette As IconPalette = IconPalette.Default) As ImageSource
            Return DXImageExtension.CreateImageSource(icon, palette:=palette, size:=IconSize.Size16)
        End Function
        Public Function GetProductImage(category As String) As ImageSource
            Select Case category
                Case "Beverages"
                    Return GetImage("tea")
                Case "Condiments"
                    Return GetImage("salt", IconPalette.Neutral)
                Case "Confections"
                    Return GetImage("cake")
                Case "DairyProducts"
                    Return GetImage("cheese")
                Case "GrainsCereals"
                    Return GetImage("corn")
                Case "MeatPoultry"
                    Return GetImage("meat")
                Case "Produce"
                    Return GetImage("apple")
                Case "Seafood"
                    Return GetImage("fish")
                Case Else
                    Return Nothing
            End Select
        End Function
        Public Function GetGroupImage(groupName As String) As ImageSource
            groupName = groupName.ToLowerInvariant()
            If groupName.Contains("administration") Then Return GetImage("user", IconPalette.Neutral)
            If groupName.Contains("inventory") Then Return GetImage("user_info")
            If groupName.Contains("manufacturing") Then Return GetImage("user_case")
            If groupName.Contains("quality") Then Return GetImage("user_lock")
            If groupName.Contains("research") Then Return GetImage("graduation_cap", IconPalette.Neutral)
            If groupName.Contains("sales") Then Return GetImage("user_green")
            Return Nothing
        End Function
        Public Function GetHeaderImage(name As String) As ImageSource
            Select Case name
                Case "BirthDate"
                    Return GetImage("alert", IconPalette.Neutral)
                Case "Country"
                    Return GetImage("earth")
                Case "FullName"
                    Return GetImage("formatting_rule_equal")
                Case "JobTitle"
                    Return GetImage("user", IconPalette.Neutral)
                Case "Phone"
                    Return GetImage("phone_call")
                Case Else
                    Return Nothing
            End Select
        End Function
    End Module
End Namespace
