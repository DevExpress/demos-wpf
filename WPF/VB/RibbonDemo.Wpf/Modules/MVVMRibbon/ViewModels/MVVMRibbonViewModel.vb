Imports System
Imports System.Collections.ObjectModel
Imports System.Linq
Imports DevExpress.IconLibrary
Imports DevExpress.Mvvm.DataAnnotations
Imports DevExpress.Mvvm.POCO
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.Core.Native

Namespace RibbonDemo
    Public Class MVVMRibbonViewModel
        Public Overridable Property Text As String
        Public Overridable Property SelectedText As String
        Public Overridable Property SelectionStart As Integer
        Public Overridable Property SelectionLength As Integer
        Public Overridable Property Categories As ObservableCollection(Of CategoryModel)
        Public Overridable Property MenuItems As ObservableCollection(Of CommandModel)
        Public ReadOnly Property RibbonMergeingService As IRibbonMergeingService
            Get
                Return GetService(Of IRibbonMergeingService)()
            End Get
        End Property

        Public Sub New()
            Categories = New ObservableCollection(Of CategoryModel)()
            MenuItems = New ObservableCollection(Of CommandModel)()
            SelectedText = String.Empty
            Dim homePage As PageModel = ViewModelSource.Create(Function() New PageModel() With {
                .Name = "Home"
            })
            Dim category As CategoryModel = ViewModelSource.Create(Of CategoryModel)()
            Categories.Add(category)
            category.Pages.Add(homePage)
            InitializeClipboardGroup(homePage)
            InitializeAdditionGroup(homePage)
        End Sub

        Private Sub InitializeAdditionGroup(homePage As PageModel)
            Dim documentPageAddGlyph = DXImageExtension.CreateImageSource("document_page_add")
            Dim addingGroup As PageGroupModel = ViewModelSource.Create(Function() New PageGroupModel() With {
                .Name = "Addition",
                .Glyph = documentPageAddGlyph
            })
            homePage.Groups.Add(addingGroup)
            Dim addGroupCommand As MyGroupCommand = ViewModelSource.Create(Function() New MyGroupCommand() With {
                .Caption = "Add",
                .LargeGlyph = documentPageAddGlyph,
                .SmallGlyph = documentPageAddGlyph
            })
            Dim parentCommand As MyParentCommand = ViewModelSource.Create(Function() New MyParentCommand(Me, MyParentCommandType.CommandCreation) With {
                .Caption = "Add New Command",
                .LargeGlyph = documentPageAddGlyph,
                .SmallGlyph = documentPageAddGlyph
            })
            Dim parentGroup As MyParentCommand = ViewModelSource.Create(Function() New MyParentCommand(Me, MyParentCommandType.GroupCreation) With {
                .Caption = "Add New Group",
                .LargeGlyph = documentPageAddGlyph,
                .SmallGlyph = documentPageAddGlyph
            })
            Dim parentPage As MyParentCommand = ViewModelSource.Create(Function() New MyParentCommand(Me, MyParentCommandType.PageCreation) With {
                .Caption = "Add New Page",
                .LargeGlyph = documentPageAddGlyph,
                .SmallGlyph = documentPageAddGlyph
            })
            addGroupCommand.Commands.Add(parentCommand)
            addGroupCommand.Commands.Add(parentGroup)
            addGroupCommand.Commands.Add(parentPage)
            addingGroup.Commands.Add(addGroupCommand)
            addingGroup.Commands.Add(parentCommand)
            addingGroup.Commands.Add(parentGroup)
            addingGroup.Commands.Add(parentPage)
            MenuItems.Add(parentCommand)
            MenuItems.Add(parentGroup)
            MenuItems.Add(parentPage)
        End Sub
        Private Sub InitializeClipboardGroup(homePage As PageModel)
            Dim clipboardContentGlyph = DXImageExtension.CreateImageSource("clipboard_content", palette:=IconPalette.Neutral)
            Dim cutGlyph = DXImageExtension.CreateImageSource("cut", palette:=IconPalette.Neutral)
            Dim copyGlyph = DXImageExtension.CreateImageSource("copy", palette:=IconPalette.Neutral)
            Dim selectAllCursorGlyph = DXImageExtension.CreateImageSource("select_all_cursor")
            Dim eraserGlyph = DXImageExtension.CreateImageSource("eraser")
            Dim clipboardGroup As PageGroupModel = ViewModelSource.Create(Function() New PageGroupModel() With {
                .Name = "Clipboard",
                .Glyph = clipboardContentGlyph
            })
            homePage.Groups.Add(clipboardGroup)
            Dim cutCommand As CommandModel = ViewModelSource.Create(Function() New CommandModel(AddressOf cutCommandExecuteFunc) With {
                .Caption = "Cut",
                .LargeGlyph = cutGlyph,
                .SmallGlyph = cutGlyph
            })
            Dim copyCommand As CommandModel = ViewModelSource.Create(Function() New CommandModel(AddressOf copyCommandExecuteFunc) With {
                .Caption = "Copy",
                .LargeGlyph = copyGlyph,
                .SmallGlyph = copyGlyph
            })
            Dim pasteCommand As CommandModel = ViewModelSource.Create(Function() New CommandModel(AddressOf pasteCommandExecuteFunc) With {
                .Caption = "Paste",
                .LargeGlyph = clipboardContentGlyph,
                .SmallGlyph = clipboardContentGlyph
            })
            Dim selectCommand As CommandModel = ViewModelSource.Create(Function() New CommandModel(AddressOf selectAllCommandExecuteFunc) With {
                .Caption = "Select All",
                .LargeGlyph = selectAllCursorGlyph,
                .SmallGlyph = selectAllCursorGlyph
            })
            Dim blankCommand As CommandModel = ViewModelSource.Create(Function() New CommandModel(AddressOf blankCommandExecuteFunc) With {
                .Caption = "Clear Page",
                .LargeGlyph = eraserGlyph,
                .SmallGlyph = eraserGlyph
            })
            clipboardGroup.Commands.Add(cutCommand)
            clipboardGroup.Commands.Add(copyCommand)
            clipboardGroup.Commands.Add(pasteCommand)
            clipboardGroup.Commands.Add(selectCommand)
            clipboardGroup.Commands.Add(blankCommand)
        End Sub
        Public Sub Clear()
            For Each cat In Categories
                cat.Clear()
            Next
            Categories.Clear()
        End Sub
        Public Sub cutCommandExecuteFunc()
            DXClipboard.SetText(SelectedText)
            SelectedText = String.Empty
        End Sub
        Public Sub copyCommandExecuteFunc()
            DXClipboard.SetText(SelectedText)
        End Sub
        Public Sub pasteCommandExecuteFunc()
            SelectedText = DXClipboard.GetText()
            SelectionStart += SelectionLength
            SelectionLength = 0
        End Sub
        Public Sub selectAllCommandExecuteFunc()
            SelectionStart = 0
            SelectionLength = If(Equals(Text, Nothing), 0, Text.Count())
        End Sub
        Public Sub blankCommandExecuteFunc()
            Text = String.Empty
        End Sub
    End Class

    Public Class CategoryModel
        Public Overridable Property Name As String
        Public Overridable Property Pages As ObservableCollection(Of PageModel)
        Public Sub New()
            Pages = New ObservableCollection(Of PageModel)()
            Name = ""
        End Sub
        Public Sub Clear()
            For Each cat In Pages
                cat.Clear()
            Next
            Pages.Clear()
        End Sub
    End Class
    <POCOViewModel>
    Public Class PageModel
        Public Sub New()
            Groups = New ObservableCollection(Of PageGroupModel)()
        End Sub
        Public Overridable Property Name As String
        Public Overridable Property Groups As ObservableCollection(Of PageGroupModel)
        Public Sub Clear()
            For Each cat In Groups
                cat.Clear()
            Next
            Groups.Clear()
        End Sub
    End Class

End Namespace
