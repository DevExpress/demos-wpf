using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.POCO;
using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Editors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace EditorsDemo {
    public partial class SVGImageModule {
        public SVGImageModule() {
            MetadataLocator.Default = MetadataLocator.Create().AddMetadata<HorizontalAlignmentMetadata>();
            InitializeComponent();
        }

        void cmbGlyphSizesEditValueChanged(object sender, EditValueChangedEventArgs e) {
            editor.EditValue = 1;
        }
    }
    public class HorizontalAlignmentMetadata {
        public static void BuildMetadata(EnumMetadataBuilder<HorizontalAlignment> builder) {
            builder.Member(HorizontalAlignment.Left).Icon("text_align_left").IconPalette("Neutral");
            builder.Member(HorizontalAlignment.Center).Icon("text_align_center").IconPalette("Neutral");
            builder.Member(HorizontalAlignment.Right).Icon("text_align_right").IconPalette("Neutral");
            builder.Member(HorizontalAlignment.Stretch).Icon("text_align_justify").IconPalette("Neutral");
        }
    }
}
