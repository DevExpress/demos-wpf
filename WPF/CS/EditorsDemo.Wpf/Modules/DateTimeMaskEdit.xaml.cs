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
using DevExpress.Xpf.Editors;

namespace EditorsDemo {
    
    
    
    public partial class DateTimeMaskEdit : EditorsDemoModule {
        public DateTimeMaskEdit() {
            InitializeComponent();
            InitValueTypeSamples();
            Loaded += new RoutedEventHandler(DateTimeMaskEdit_Loaded);
        }
        void InitValueTypeSamples() {
            dateTimeOffset.EditValue = new DateTimeOffset(2009, 2, 9, 3, 14, 48, TimeSpan.FromHours(-5));
            
            timeZone.TimeZone = FindTimeZone("Tokyo Standard Time");
            timeZone.EditValue = new DateTimeOffset(2009, 2, 9, 3, 14, 48, TimeSpan.Zero);
#if NET
            dateOnly.MaskType = MaskType.DateOnly;
            dateOnly.Mask = "D";
            dateOnly.EditValue = new DateOnly(2009, 2, 9);
            timeOnly.MaskType = MaskType.TimeOnly;
            timeOnly.Mask = "T";
            timeOnly.EditValue = new TimeOnly(3, 14, 48);
#else
            dateOnlyTimeOnlyPanel.Visibility = Visibility.Collapsed;
#endif
        }
        static TimeZoneInfo FindTimeZone(string id) {
            try {
                return TimeZoneInfo.FindSystemTimeZoneById(id);
            }
            catch(TimeZoneNotFoundException) {
                return TimeZoneInfo.Utc;
            }
        }
        void DateTimeMaskEdit_Loaded(object sender, RoutedEventArgs e) {
            full.Focus();
        }
        private void EditorGotFocus(object sender, RoutedEventArgs e) {
            mask.FocusedEditor = sender as TextEdit;
        }
    }
}
