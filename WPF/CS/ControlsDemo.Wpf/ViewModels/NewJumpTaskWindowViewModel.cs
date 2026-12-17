using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Windows;
using CommonDemo.Helpers;
using DevExpress.IconLibrary;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Utils;
using DevExpress.Xpf.Core.Native;

namespace ControlsDemo {
    [POCOViewModel(ImplementIDataErrorInfo = true)]
    public class NewJumpTaskWindowViewModel {
        public NewJumpTaskWindowViewModel() {
            Icons = new NamedIcon[] {
                new NamedIcon() {
                    Caption = "Moon",
                    Icon = ImagesHelper.GetIcon("moon", size: IconSize.Size16) },
                new NamedIcon() {
                    Caption = "Sun",
                    Icon = ImagesHelper.GetIcon("sun", size: IconSize.Size16) }
            };
            CustomCategory = "";
            Title = "Title";
            Description = "";
            MessageText = "Message";
            Icon = Icons.ElementAt(0);
        }
        public IEnumerable<NamedIcon> Icons { get; set; }
        public virtual string CustomCategory { get; set; }
        [Required]
        public virtual string Title { get; set; }
        public virtual NamedIcon Icon { get; set; }
        public virtual string Description { get; set; }
        public virtual string MessageText { get; set; }
    }
}
