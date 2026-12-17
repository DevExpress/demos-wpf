using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using DevExpress.IconLibrary;

namespace TreeListDemo.Data {
    public class FileSystemImages {
        private static readonly Dictionary<string, ImageSource> images = new Dictionary<string, ImageSource>();

        private static ImageSource ImageGet(string name, IconPalette palette = IconPalette.Default) {
            ImageSource image = null;
            if(images.TryGetValue(name, out image))
                return image;
            image = ImageHelper.GetImage(name, palette);
            images.Add(name, image);
            return image;
        }

        public static ImageSource FileImage {
            get {
                return ImageGet("document", IconPalette.Neutral);
            }
        }
        public static ImageSource DiskImage {
            get {
                return ImageGet("data_storage");
            }
        }

        public static ImageSource ClosedFolderImage {
            get {
                return ImageGet("folder");
            }
        }
        public static ImageSource OpenedFolderImage {
            get {
                return ImageGet("folder_open");
            }
        }
    }
}
