using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using DevExpress.IconLibrary;
using DevExpress.Xpf.Core;

namespace TreeListDemo {
    public static class ImageHelper {
        public static ImageSource GetImage(string icon, IconPalette palette = IconPalette.Default) {
            return DXImageExtension.CreateImageSource(icon, palette: palette, size: IconSize.Size16);
        }
        public static ImageSource GetProductImage(string category) {
            switch(category) {
                case "Beverages": return GetImage("tea");
                case "Condiments": return GetImage("salt", IconPalette.Neutral);
                case "Confections": return GetImage("cake");
                case "DairyProducts": return GetImage("cheese");
                case "GrainsCereals": return GetImage("corn");
                case "MeatPoultry": return GetImage("meat");
                case "Produce": return GetImage("apple");
                case "Seafood": return GetImage("fish");
                default: return null;
            }
        }
        public static ImageSource GetGroupImage(string groupName) {
            groupName = groupName.ToLowerInvariant();
            if(groupName.Contains("administration"))
                return GetImage("user", IconPalette.Neutral);
            if(groupName.Contains("inventory"))
                return GetImage("user_info");
            if(groupName.Contains("manufacturing"))
                return GetImage("user_case");
            if(groupName.Contains("quality"))
                return GetImage("user_lock");
            if(groupName.Contains("research"))
                return GetImage("graduation_cap", IconPalette.Neutral);
            if(groupName.Contains("sales"))
                return GetImage("user_green");
            return null;
        }
        public static ImageSource GetHeaderImage(string name) {
            switch(name) {
                case "BirthDate": return GetImage("alert", IconPalette.Neutral);
                case "Country": return GetImage("earth");
                case "FullName": return GetImage("formatting_rule_equal");
                case "JobTitle": return GetImage("user", IconPalette.Neutral);
                case "Phone": return GetImage("phone_call");
                default: return null;
            }
        }
    }
}
