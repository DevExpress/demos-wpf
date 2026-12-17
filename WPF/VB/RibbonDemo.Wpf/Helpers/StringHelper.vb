Namespace RibbonDemo
    Public Module StringHelper
        Public Function Split(str As String, separators As String) As String()
            Return str.Split(separators.ToCharArray())
        End Function
    End Module
End Namespace
