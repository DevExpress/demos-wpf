using System.Windows;
using System.Windows.Controls;

namespace BarsDemo {
    public class CommandTemplateSelector : DataTemplateSelector {
        public DataTemplate SubItemTemplate { get; set; }
        public DataTemplate ItemTemplate { get; set; }
        public override DataTemplate SelectTemplate(object item, DependencyObject container) {
            if(item != null && item is BarButtonInfo) {
                if(item is GroupBarButtonInfo)
                    return SubItemTemplate;
                else
                    return ItemTemplate;
            }
            return null;
        }
    }
}
