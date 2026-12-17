Imports DevExpress.Xpf.DemoBase.DemoTesting

Namespace DialogsDemo.Tests
    Public Class DialogsCheckAllDemosFixture
        Inherits CheckAllDemosFixture
    End Class
    Public Class DialogsDemoModulesAccessor
        Inherits DemoModulesAccessor(Of DialogsDemoModule)
        Public Sub New(fixture As BaseDemoTestingFixture)
            MyBase.New(fixture)
        End Sub
    End Class
    Public MustInherit Class BaseDialogsDemoTestingFixture
        Inherits BaseDemoTestingFixture
        Private _ModuleAccessor As DialogsDemo.Tests.DialogsDemoModulesAccessor

        Protected Property ModuleAccessor As DialogsDemoModulesAccessor
            Get
                Return _ModuleAccessor
            End Get
            Private Set(value As DialogsDemoModulesAccessor)
                _ModuleAccessor = value
            End Set
        End Property
        Public Sub New()
            ModuleAccessor = GetModulesAccessor()
        End Sub
        Protected MustOverride Function GetModulesAccessor() As DialogsDemoModulesAccessor
    End Class
End Namespace
