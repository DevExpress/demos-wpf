using DevExpress.IconLibrary;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.DemoBase;
using System;
using System.Collections.Generic;

namespace BarsDemo {

    [CodeFile("ViewModels/ImplicitDataTemplatesModel.(cs)")]
    public partial class ImplicitDataTemplates : BarsDemoModule {
        public ImplicitDataTemplates() {
            InitializeComponent();
            DataContext = new List<CommandModel> {
                new GroupModel() {
                    Caption = "File",
                    Glyph = DXImageExtension.CreateImageSource("home"),
                    Commands = new List<CommandModel>() {
                        new CommandModel() { Caption = "New", Glyph = DXImageExtension.CreateImageSource("document", palette: IconPalette.Neutral) },
                        new CommandModel() { Caption = "Open", Glyph = DXImageExtension.CreateImageSource("folder_open") },
                        new CommandModel() { Caption = "Save", Glyph = DXImageExtension.CreateImageSource("save", palette: IconPalette.Neutral) }
                    }
                },
                new CommandModel() { Caption = "Settings", Glyph = DXImageExtension.CreateImageSource("settings_gear_multiple") },
                new EditorModel() { Caption = "Search:", Glyph = DXImageExtension.CreateImageSource("binoculars_find", palette: IconPalette.Neutral) },
                new LabelModel() { Content = DateTime.Now }
            };
        }
    }
}
