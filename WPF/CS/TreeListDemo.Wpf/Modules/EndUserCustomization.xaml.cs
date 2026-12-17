using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.DemoBase.DataClasses;
using DevExpress.Xpf.Grid;

namespace TreeListDemo {
    public partial class EndUserCustomization : TreeListDemoModule {
        int maxId;
        public EndUserCustomization() {
            InitializeComponent();
            MainWindow.InitRibbon(treeList);
            maxId = EmployeesWithPhotoData.DataSource.Max(x => x.Id);
        }

        void lbSummary_SelectedIndexChanged(object sender, RoutedEventArgs e) {
            if(lbSummary.SelectedIndex == 0) {
                TreeListControl.View.TotalSummaryPosition = TotalSummaryPosition.Bottom;
                TreeListControl.View.ShowFixedTotalSummary = false;
            }
            else {
                TreeListControl.View.TotalSummaryPosition = TotalSummaryPosition.None;
                TreeListControl.View.ShowFixedTotalSummary = true;
            }
        }
        void OnInitNewNode(object sender, DevExpress.Xpf.Grid.TreeList.TreeListNodeEventArgs e) {
            maxId += 1;
            view.SetNodeValue(e.Node, "Id",  maxId);
        }
    }
    public class EmployeeCategoryImageSelector : TreeListNodeImageSelector, IValueConverter {
        static EmployeeCategoryImageSelector() {
            ImageCache = new Dictionary<string, System.Windows.Media.ImageSource>();
        }
        static Dictionary<string, System.Windows.Media.ImageSource> ImageCache;
        public override System.Windows.Media.ImageSource Select(DevExpress.Xpf.Grid.TreeList.TreeListRowData rowData) {
            Employee empl = (rowData.Row as Employee);
            if(empl == null) return null;
            return GetImageByGroupName(empl.GroupName);
        }

        public static ImageSource GetImageByGroupName(string groupName) {
            if(groupName == null) return null;
            ImageSource value;
            if(ImageCache.TryGetValue(groupName, out value))
                return value;
            var image = ImageHelper.GetGroupImage(groupName);
            ImageCache.Add(groupName, image);
            return image;
        }

        object IValueConverter.Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) {
            return GetImageByGroupName((string)value);
        }

        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) {
            throw new NotImplementedException();
        }
    }
    #region Converters
    public class NavigationStyleToIsEnabledConverter : IValueConverter {
        object IValueConverter.Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) {
            if(value == null)
                return true;
            return ((GridViewNavigationStyle)value) != GridViewNavigationStyle.Row;
        }
        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) {
            throw new NotImplementedException();
        }
    }
    public class HeaderToImageConverter : IValueConverter {
        object IValueConverter.Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) {
            if(value == null)
                return null;
            return ImageHelper.GetHeaderImage(((string)value).Replace(" ", String.Empty));
        }
        object IValueConverter.ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) {
            throw new NotImplementedException();
        }
    }

    #endregion
}
