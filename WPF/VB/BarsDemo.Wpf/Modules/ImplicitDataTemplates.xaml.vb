Imports DevExpress.IconLibrary
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.DemoBase
Imports System.Collections.Generic

Namespace BarsDemo

    <CodeFile("ViewModels/ImplicitDataTemplatesModel.(cs)")>
    Public Partial Class ImplicitDataTemplates
        Inherits BarsDemoModule
        Public Sub New()
            InitializeComponent()
            DataContext = New List(Of CommandModel) From {
                New GroupModel() With {
                    .Caption = "File",
                    .Glyph = DXImageExtension.CreateImageSource("home"),
                    .Commands = New List(Of CommandModel)() From {
                        New CommandModel() With {
                            .Caption = "New",
                            .Glyph = DXImageExtension.CreateImageSource("document", palette:=IconPalette.Neutral)
                        },
                        New CommandModel() With {
                            .Caption = "Open",
                            .Glyph = DXImageExtension.CreateImageSource("folder_open")
                        },
                        New CommandModel() With {
                            .Caption = "Save",
                            .Glyph = DXImageExtension.CreateImageSource("save", palette:=IconPalette.Neutral)
                        }
                    }
                },
                New CommandModel() With {
                    .Caption = "Settings",
                    .Glyph = DXImageExtension.CreateImageSource("settings_gear_multiple")
                },
                New EditorModel() With {
                    .Caption = "Search:",
                    .Glyph = DXImageExtension.CreateImageSource("binoculars_find", palette:=IconPalette.Neutral)
                },
                New LabelModel() With {
                    .Content = Date.Now
                }
            }
        End Sub
    End Class
End Namespace
