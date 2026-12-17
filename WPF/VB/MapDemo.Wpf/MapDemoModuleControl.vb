Imports DevExpress.Xpf.DemoBase

Namespace MapDemo
    Public Class MapDemoModule
        Inherits DemoModule
        Protected Overrides Sub Hide()
            For Each map In FindMap(Me)
                map.HideToolTip()
            Next
            MyBase.Hide()
        End Sub
    End Class
End Namespace
