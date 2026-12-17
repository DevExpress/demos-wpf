using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Data;
using DevExpress.IconLibrary;
using DevExpress.Xpf.Core;
using EditorsDemo.Utils;

namespace EditorsDemo {
    public class GroupNameToImageConverter : IValueConverter {
        static GroupNameToImageConverter() {
            Instance = new GroupNameToImageConverter();
        }
        public static GroupNameToImageConverter Instance { get; private set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) {
            var group = value != null ? value.ToString().ToLower() : string.Empty;
            if(group.Contains("administration"))
                return DXImageExtension.CreateImageSource("user", palette: IconPalette.Neutral);
            if(group.Contains("inventory"))
                return DXImageExtension.CreateImageSource("user_info");
            if(group.Contains("manufacturing"))
                return DXImageExtension.CreateImageSource("user_case");
            if(group.Contains("quality"))
                return DXImageExtension.CreateImageSource("user_lock");
            if(group.Contains("research"))
                return DXImageExtension.CreateImageSource("graduation_cap", palette: IconPalette.Neutral);
            if(group.Contains("sales"))
                return DXImageExtension.CreateImageSource("user_green");
            return null;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) {
            throw new NotImplementedException();
        }
    }
    public class ProductItemToImageConverter : IValueConverter {

        static ProductItemToImageConverter() {
            Instance = new ProductItemToImageConverter();
        }
        public static ProductItemToImageConverter Instance { get; private set; }

        readonly Regex regex = new Regex(@"[^A-Z]+", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) {
            var category = value != null ? value.ToString() : string.Empty;
            return !string.IsNullOrEmpty(category) ? ImageHelper.GetProductImage(Clear(category)) : null;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) {
            throw new NotImplementedException();
        }

        string Clear(string category) {
            return regex.Replace(category, "");
        }
    }
}
