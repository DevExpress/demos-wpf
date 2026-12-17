Imports System
Imports DevExpress.Xpf.Core.Native
Imports DevExpress.Xpf.DemoBase.DemoTesting

Namespace TreeMapDemo.Tests
    Public Class TreeMapCheckAllDemosFixture
        Inherits CheckAllDemosFixture
        Protected Overrides Function AllowSwitchToTheTheme(moduleType As Type, theme As ITheme) As Boolean
            Return False
        End Function
        Protected Overrides Function CheckMemoryLeaks(moduleType As Type) As Boolean
            Return False 'TODO True
        End Function
    End Class
End Namespace
