using System.Collections.Generic;
using System.Windows.Media;

namespace BarsDemo {
    public class CommandModel {
        public string Caption { get; set; }
        public ImageSource Glyph { get; set; }
    }
    public class GroupModel : CommandModel {
        public List<CommandModel> Commands { get; set; }
    }
    public class EditorModel : CommandModel {
        public object EditValue { get; set; }
    }
    public class LabelModel : CommandModel {
        public object Content { get; set; }
    }
}
