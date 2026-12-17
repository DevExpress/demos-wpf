using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using DevExpress.IconLibrary;
using DevExpress.Xpf.Core;

namespace PropertyGridDemo {
    public static class ImageHelper {
        public static ImageSource GetProductImage(string category) {
            switch(category) {
                case "Beverages": return GetIcon("tea");
                case "Condiments": return GetIcon("salt", IconPalette.Neutral);
                case "Confections": return GetIcon("cake");
                case "DairyProducts": return GetIcon("cheese");
                case "GrainsCereals": return GetIcon("corn");
                case "MeatPoultry": return GetIcon("meat");
                case "Produce": return GetIcon("apple");
                case "Seafood": return GetIcon("fish");
                default: return null;
            }
        }
        static ImageSource GetIcon(string icon, IconPalette palette = IconPalette.Default) {
            return DXImageExtension.CreateImageSource(icon, palette: palette, size: IconSize.Size16);
        }
    }
}
