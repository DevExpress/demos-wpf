using System;
using System.Globalization;
using System.Windows.Data;
using DevExpress.Xpf.Core;

namespace GridDemo {
    public partial class CheckBoxColumn : GridDemoModule {
        public CheckBoxColumn() {
            InitializeComponent();
            MainWindow.CommonRibbon.ExportGrid = grid;
            MainWindow.CommonRibbon.ReportService = rmsCheckBoxColumn;
        }
    }

    public class ProductIdToImageConverter : IValueConverter {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) {
            int categoryId = 0;
            if(value == null || !int.TryParse(value.ToString(), out categoryId))
                return null;
            switch(categoryId) {
                case 1: return DemoImages.GetProductImage("Beverages");
                case 2: return DemoImages.GetProductImage("Condiments");
                case 3: return DemoImages.GetProductImage("Confections");
                case 4: return DemoImages.GetProductImage("DairyProducts");
                case 5: return DemoImages.GetProductImage("GrainsCereals");
                case 6: return DemoImages.GetProductImage("MeatPoultry");
                case 7: return DemoImages.GetProductImage("Produce");
                case 8: return DemoImages.GetProductImage("Seafood");
                default: return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) {
            throw new NotImplementedException();
        }
    }
}
