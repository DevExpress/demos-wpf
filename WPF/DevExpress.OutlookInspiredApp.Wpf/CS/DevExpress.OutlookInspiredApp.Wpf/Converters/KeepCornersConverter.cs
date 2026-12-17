using System;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

namespace DevExpress.DevAV {
    public class KeepCornersConverter : MarkupExtension, IValueConverter {
        public override object ProvideValue(IServiceProvider serviceProvider) {
            return this;
        }
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) {
            if(!(value is CornerRadius))
                return default(CornerRadius);
            CornerRadius source = (CornerRadius)value;
            CornerRadius result = new CornerRadius(0);
            foreach(string corner in (parameter as string ?? string.Empty).Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)) {
                switch(corner) {
                    case "TopLeft": result.TopLeft = source.TopLeft; break;
                    case "TopRight": result.TopRight = source.TopRight; break;
                    case "BottomRight": result.BottomRight = source.BottomRight; break;
                    case "BottomLeft": result.BottomLeft = source.BottomLeft; break;
                }
            }
            return result;
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) {
            return Binding.DoNothing;
        }
    }
}
