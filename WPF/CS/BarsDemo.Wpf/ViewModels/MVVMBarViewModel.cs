using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using DevExpress.IconLibrary;
using DevExpress.Mvvm;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.POCO;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Core.Native;

namespace BarsDemo {
    public class MVVMBarViewModel {
        public IMessageBoxService MessageBoxService { get { return this.GetService<IMessageBoxService>(); } }
        public MVVMBarViewModel() {
            Bars = new ObservableCollection<BarViewModel>();
            SelectedText = string.Empty;
            Text = string.Empty;
            InitializeClipboardBar();
            InitializeAdditionBar();
        }
        void InitializeAdditionBar() {
            var documentPageAddGlyph = DXImageExtension.CreateImageSource("document_page_add");
            BarViewModel addingBar = ViewModelSource.Create(() => new BarViewModel() { Name = "Addition" });
            Bars.Add(addingBar);
            var addGroupCommand = ViewModelSource.Create(() => new GroupBarButtonInfo() { Caption = "Add", SmallGlyph = documentPageAddGlyph });
            var parentCommand = ViewModelSource.Create(() => new ParentBarButtonInfo(this, MyParentCommandType.CommandCreation) { Caption = "Add Command", SmallGlyph = documentPageAddGlyph });
            var parentBar = ViewModelSource.Create(() => new ParentBarButtonInfo(this, MyParentCommandType.BarCreation) { Caption = "Add Bar", SmallGlyph = documentPageAddGlyph });
            addGroupCommand.Commands.Add(parentCommand);
            addGroupCommand.Commands.Add(parentBar);
            addingBar.Commands.Add(addGroupCommand);
            addingBar.Commands.Add(parentCommand);
            addingBar.Commands.Add(parentBar);
        }
        void InitializeClipboardBar() {
            var cutGlyph = DXImageExtension.CreateImageSource("cut", palette: IconPalette.Neutral);
            var copyGlyph = DXImageExtension.CreateImageSource("copy", palette: IconPalette.Neutral);
            var clipboardContentGlyph = DXImageExtension.CreateImageSource("clipboard_content", palette: IconPalette.Neutral);
            var selectAllCursorGlyph = DXImageExtension.CreateImageSource("select_all_cursor");
            var eraserGlyph = DXImageExtension.CreateImageSource("eraser");
            BarViewModel clipboardBar = ViewModelSource.Create(() => new BarViewModel() { Name = "Clipboard" });
            Bars.Add(clipboardBar);
            var cutCommand = ViewModelSource.Create(() => new BarButtonInfo(cutCommandExecuteFunc) { Caption = "Cut", SmallGlyph = cutGlyph });
            var copyCommand = ViewModelSource.Create(() => new BarButtonInfo(copyCommandExecuteFunc) { Caption = "Copy", SmallGlyph = copyGlyph });
            var pasteCommand = ViewModelSource.Create(() => new BarButtonInfo(pasteCommandExecuteFunc) { Caption = "Paste", SmallGlyph = clipboardContentGlyph });
            var selectCommand = ViewModelSource.Create(() => new BarButtonInfo(selectAllCommandExecuteFunc) { Caption = "Select All", SmallGlyph = selectAllCursorGlyph });
            var blankCommand = ViewModelSource.Create(() => new BarButtonInfo(blankCommandExecuteFunc) { Caption = "Clear Page", SmallGlyph = eraserGlyph });
            clipboardBar.Commands.Add(cutCommand);
            clipboardBar.Commands.Add(copyCommand);
            clipboardBar.Commands.Add(pasteCommand);
            clipboardBar.Commands.Add(selectCommand);
            clipboardBar.Commands.Add(blankCommand);
        }
        public virtual ObservableCollection<BarViewModel> Bars { get; set; }
        public virtual string Text { get; set; }
        public virtual string SelectedText { get; set; }
        public virtual int SelectionStart { get; set; }
        public virtual int SelectionLength { get; set; }
        #region CommandFuncs
        public void cutCommandExecuteFunc() {
            OnCopyExecute();
            SelectedText = String.Empty;
        }
        public void copyCommandExecuteFunc() {
            OnCopyExecute();
        }

        public void pasteCommandExecuteFunc() {
            SelectedText = DXClipboard.GetText();
            SelectionStart += SelectionLength;
            SelectionLength = 0;
        }
        public void selectAllCommandExecuteFunc() {
            SelectionStart = 0;
            SelectionLength = string.IsNullOrEmpty(Text) ?  0 : Text.Count();
        }
        public void blankCommandExecuteFunc() {
            Text = string.Empty;
        }
        #endregion

        void OnCopyExecute() {
            DXClipboard.SetText(SelectedText);
        }
    }
    [POCOViewModel]
    public class BarViewModel {
        public BarViewModel() {
            Name = "";
            Commands = new ObservableCollection<BarButtonInfo>();
        }
        public virtual string Name { get; set; }
        public virtual ObservableCollection<BarButtonInfo> Commands { get; set; }
    }
}
