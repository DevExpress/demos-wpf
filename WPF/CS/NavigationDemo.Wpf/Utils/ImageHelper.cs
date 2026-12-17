using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using DevExpress.IconLibrary;
using DevExpress.Internal;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Core.Native;
using System.Collections.ObjectModel;

namespace NavigationDemo.Utils {
    public static class ImageHelper {
        public static ImageSource GetEmployeeDepartmentImage(string departmentName) {
            var name = departmentName.ToLower();
            if(name.Contains("administration"))
                return DXImageExtension.CreateImageSource("user", palette: IconPalette.Neutral);
            if(name.Contains("inventory"))
                return DXImageExtension.CreateImageSource("user_info");
            if(name.Contains("manufacturing"))
                return DXImageExtension.CreateImageSource("user_case");
            if(name.Contains("quality"))
                return DXImageExtension.CreateImageSource("user_lock");
            if(name.Contains("research"))
                return DXImageExtension.CreateImageSource("graduation_cap", palette: IconPalette.Neutral);
            if(name.Contains("sales"))
                return DXImageExtension.CreateImageSource("user_green");
            return null;
        }
    }
    public class PhotoInfo {
        public PhotoInfo(string uri, int rating) {
            Image = new BitmapImage(new Uri(uri));
            Dimension = string.Format("{0}x{1}", Image.Width, Image.Height);
            Size = string.Format("{0} KB", (new FileInfo(uri).Length / 1024).ToString());
            Name = Path.GetFileName(uri);
            Uri = uri;
            Rating = rating;
        }
        public ImageSource Image { get; private set; }
        public string Uri { get; private set; }
        public string Dimension { get; private set; }
        public string Name { get; private set; }
        public string Size { get; private set; }
        public virtual int Rating { get; set; }
    }
}
