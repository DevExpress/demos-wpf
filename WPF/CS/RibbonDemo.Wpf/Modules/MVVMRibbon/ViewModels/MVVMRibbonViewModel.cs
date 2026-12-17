using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using DevExpress.IconLibrary;
using DevExpress.Mvvm.DataAnnotations;
using DevExpress.Mvvm.POCO;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Core.Native;

namespace RibbonDemo {
    public class MVVMRibbonViewModel {
        public virtual string Text { get; set; }
        public virtual string SelectedText { get; set; }
        public virtual int SelectionStart { get; set; }
        public virtual int SelectionLength { get; set; }
        public virtual ObservableCollection<CategoryModel> Categories { get; set; }
        public virtual ObservableCollection<CommandModel> MenuItems { get; set; }
        public IRibbonMergeingService RibbonMergeingService { get { return this.GetService<IRibbonMergeingService>(); } }

        public MVVMRibbonViewModel() {
            Categories = new ObservableCollection<CategoryModel>();
            MenuItems = new ObservableCollection<CommandModel>();
            SelectedText = string.Empty;
            PageModel homePage = ViewModelSource.Create(() => new PageModel() { Name = "Home" });
            CategoryModel category = ViewModelSource.Create<CategoryModel>();
            Categories.Add(category);
            category.Pages.Add(homePage);
            InitializeClipboardGroup(homePage);
            InitializeAdditionGroup(homePage);
        }

        void InitializeAdditionGroup(PageModel homePage) {
            var documentPageAddGlyph = DXImageExtension.CreateImageSource("document_page_add");
            PageGroupModel addingGroup = ViewModelSource.Create(() => new PageGroupModel() { Name = "Addition", Glyph = documentPageAddGlyph });
            homePage.Groups.Add(addingGroup);
            MyGroupCommand addGroupCommand = ViewModelSource.Create(() => new MyGroupCommand() { Caption = "Add", LargeGlyph = documentPageAddGlyph, SmallGlyph = documentPageAddGlyph });
            MyParentCommand parentCommand = ViewModelSource.Create(() => new MyParentCommand(this, MyParentCommandType.CommandCreation) { Caption = "Add New Command", LargeGlyph = documentPageAddGlyph, SmallGlyph = documentPageAddGlyph });
            MyParentCommand parentGroup = ViewModelSource.Create(() => new MyParentCommand(this, MyParentCommandType.GroupCreation) { Caption = "Add New Group", LargeGlyph = documentPageAddGlyph, SmallGlyph = documentPageAddGlyph });
            MyParentCommand parentPage = ViewModelSource.Create(() => new MyParentCommand(this, MyParentCommandType.PageCreation) { Caption = "Add New Page", LargeGlyph = documentPageAddGlyph, SmallGlyph = documentPageAddGlyph });
            addGroupCommand.Commands.Add(parentCommand);
            addGroupCommand.Commands.Add(parentGroup);
            addGroupCommand.Commands.Add(parentPage);
            addingGroup.Commands.Add(addGroupCommand);
            addingGroup.Commands.Add(parentCommand);
            addingGroup.Commands.Add(parentGroup);
            addingGroup.Commands.Add(parentPage);
            MenuItems.Add(parentCommand);
            MenuItems.Add(parentGroup);
            MenuItems.Add(parentPage);
        }
        void InitializeClipboardGroup(PageModel homePage) {
            var clipboardContentGlyph = DXImageExtension.CreateImageSource("clipboard_content", palette: IconPalette.Neutral);
            var cutGlyph = DXImageExtension.CreateImageSource("cut", palette: IconPalette.Neutral);
            var copyGlyph = DXImageExtension.CreateImageSource("copy", palette: IconPalette.Neutral);
            var selectAllCursorGlyph = DXImageExtension.CreateImageSource("select_all_cursor");
            var eraserGlyph = DXImageExtension.CreateImageSource("eraser");
            PageGroupModel clipboardGroup = ViewModelSource.Create(() => new PageGroupModel() { Name = "Clipboard", Glyph = clipboardContentGlyph });
            homePage.Groups.Add(clipboardGroup);
            CommandModel cutCommand = ViewModelSource.Create(() => new CommandModel(cutCommandExecuteFunc) { Caption = "Cut", LargeGlyph = cutGlyph, SmallGlyph = cutGlyph });
            CommandModel copyCommand = ViewModelSource.Create(() => new CommandModel(copyCommandExecuteFunc) { Caption = "Copy", LargeGlyph = copyGlyph, SmallGlyph = copyGlyph });
            CommandModel pasteCommand = ViewModelSource.Create(() => new CommandModel(pasteCommandExecuteFunc) { Caption = "Paste", LargeGlyph = clipboardContentGlyph, SmallGlyph = clipboardContentGlyph });
            CommandModel selectCommand = ViewModelSource.Create(() => new CommandModel(selectAllCommandExecuteFunc) { Caption = "Select All", LargeGlyph = selectAllCursorGlyph, SmallGlyph = selectAllCursorGlyph });
            CommandModel blankCommand = ViewModelSource.Create(() => new CommandModel(blankCommandExecuteFunc) { Caption = "Clear Page", LargeGlyph = eraserGlyph, SmallGlyph = eraserGlyph });
            clipboardGroup.Commands.Add(cutCommand);
            clipboardGroup.Commands.Add(copyCommand);
            clipboardGroup.Commands.Add(pasteCommand);
            clipboardGroup.Commands.Add(selectCommand);
            clipboardGroup.Commands.Add(blankCommand);
        }
        public void Clear() {
            foreach(CategoryModel cat in Categories) {
                cat.Clear();
            }
            Categories.Clear();
        }
        public void cutCommandExecuteFunc() {
            DXClipboard.SetText(SelectedText);
            SelectedText = String.Empty;
        }
        public void copyCommandExecuteFunc() {
            DXClipboard.SetText(SelectedText);
        }
        public void pasteCommandExecuteFunc() {
            SelectedText = DXClipboard.GetText();
            SelectionStart += SelectionLength;
            SelectionLength = 0;
        }
        public void selectAllCommandExecuteFunc() {
            SelectionStart = 0;
            SelectionLength = Text == null ? 0 : Text.Count();
        }
        public void blankCommandExecuteFunc() {
            Text = string.Empty;
        }
    }

    public class CategoryModel {
        public virtual string Name { get; set; }
        public virtual ObservableCollection<PageModel> Pages { get; set; }
        public CategoryModel() {
            Pages = new ObservableCollection<PageModel>();
            Name = "";
        }
        public void Clear() {
            foreach(PageModel cat in Pages) {
                cat.Clear();
            }
            Pages.Clear();
        }
    }
    [POCOViewModel]
    public class PageModel {
        public PageModel() {
            Groups = new ObservableCollection<PageGroupModel>();
        }
        public virtual string Name { get; set; }
        public virtual ObservableCollection<PageGroupModel> Groups { get; set; }
        public void Clear() {
            foreach(PageGroupModel cat in Groups) {
                cat.Clear();
            }
            Groups.Clear();
        }
    }

}
