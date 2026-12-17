using System;
using System.Windows.Data;
using System.Windows.Markup;

namespace DevExpress.DevAV {
    public class EnumToBooleanConverter : MarkupExtension, IValueConverter {
        public override object ProvideValue(IServiceProvider serviceProvider) {
            return this;
        }
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) {
            return Equals(value, parameter);
        }
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) {
            return Equals(value, true) ? parameter : Binding.DoNothing;
        }
    }
}
