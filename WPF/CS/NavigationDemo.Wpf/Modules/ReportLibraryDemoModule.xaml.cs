using System;
using System.Windows.Media;
using DevExpress.IconLibrary;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.DemoBase;
using DevExpress.Xpf.Grid;
using DevExpress.Xpf.Grid.TreeList;

namespace NavigationDemo {
    [CodeFile("ViewModels/ReportLibraryViewModel.(cs)")]
    public partial class ReportLibraryDemoModule : AccordionDemoModule {
        public ReportLibraryDemoModule() {
            InitializeComponent();
        }
    }
    public class ReportLibraryNodeImageSelector : TreeListNodeImageSelector {
        static readonly ImageSource Folder = DXImageExtension.CreateImageSource("folder_open");
        static readonly ImageSource Report = DXImageExtension.CreateImageSource("clipboard_content", palette: IconPalette.Neutral);
        public override ImageSource Select(TreeListRowData rowData) {
            return ((ReportLibraryNode)rowData.Row).IsFolder ? Folder : Report;
        }
    }
}
