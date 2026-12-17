Imports DevExpress.Xpf.DemoBase
Imports MVVMDemo.DXDataTemplateSelector

Namespace MVVMDemo
    Public Partial Class DXDataTemplateSelectorModule
        Inherits MVVMDemoModule
        Protected Overrides Function CreateShowcases() As IShowcaseInfo()
            Const path = "Modules/DXDataTemplateSelector"
            Const uri = "119428/MVVM-Framework/DXBinding/DXDataTemplateSelector"
            Return New ShowcaseInfo() {LoadShowcase("Declarative DataTemplateSelector", uri, path, {GetType(DeclarativeDataTemplateSelectorView), GetType(UserRoleInfo)}), LoadShowcase("Using DXBinding", uri, path, {GetType(UsingDXBindingView), GetType(UserRoleInfo)})}
        End Function
    End Class
End Namespace
