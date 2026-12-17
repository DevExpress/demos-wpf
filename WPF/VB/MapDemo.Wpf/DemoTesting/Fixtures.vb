Imports System
Imports DevExpress.Xpf.Core.Native
Imports DevExpress.Xpf.DemoBase.DemoTesting

Namespace MapDemo.Tests
    Public Class MapCheckAllDemosFixture
        Inherits CheckAllDemosFixture
        Protected Overrides Function AllowSwitchToTheTheme(moduleType As Type, theme As ITheme) As Boolean
            Return False
        End Function
        Protected Overrides Function CheckMemoryLeaks(moduleType As Type) As Boolean
            Return False
        End Function
    End Class
End Namespace
