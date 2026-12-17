Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Linq
Imports System.Windows.Input
Imports System.Windows.Media
Imports DevExpress.IconLibrary
Imports DevExpress.Mvvm
Imports DevExpress.Mvvm.DataAnnotations
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.Grid
Imports DevExpress.Xpf.WindowsUI

Namespace WindowsUIDemo
#Region "HamburgerMenuItemsModels "
    Public MustInherit Class BottomBarItemViewModelBase
        Inherits BindableBase
        Private _placement As HamburgerMenuBottomBarItemPlacement = HamburgerMenuBottomBarItemPlacement.Left
        Private _icon As ImageSource = Nothing

        Public Property Placement As HamburgerMenuBottomBarItemPlacement
            Get
                Return _placement
            End Get
            Set(value As HamburgerMenuBottomBarItemPlacement)
                SetProperty(_placement, value, "Placement")
            End Set
        End Property
        Public Property Icon As ImageSource
            Get
                Return _icon
            End Get
            Set(value As ImageSource)
                SetProperty(_icon, value, "Icon")
            End Set
        End Property

        Public Sub New(icon As String)
            Me.Icon = HamburgerItemViewModelBase.GetIconFromName(icon)
        End Sub
    End Class
    Public Class BottomBarNavigationItemModel
        Inherits BottomBarItemViewModelBase
        Private _navigationTargetType As Type = Nothing
        Private _command As ICommand = Nothing

        Public Property NavigationTargetType As Type
            Get
                Return _navigationTargetType
            End Get
            Set(value As Type)
                SetProperty(_navigationTargetType, value, "NavigationTargetType")
            End Set
        End Property
        Public Property Command As ICommand
            Get
                Return _command
            End Get
            Set(value As ICommand)
                SetProperty(_command, value, "Command")
            End Set
        End Property

        Public Sub New(icon As String, navigationTargetType As Type, Optional command As ICommand = Nothing)
            MyBase.New(icon)
            Me.Command = command
            Me.NavigationTargetType = navigationTargetType
        End Sub
    End Class
    Public Class BottomBarCheckItemViewModel
        Inherits BottomBarItemViewModelBase
        Private _isChecked As Boolean? = Nothing

        Public Property IsChecked As Boolean?
            Get
                Return _isChecked
            End Get
            Set(value As Boolean?)
                SetProperty(_isChecked, value, "IsChecked", New Action(AddressOf OnIsCheckedChanged))
            End Set
        End Property

        Private checkedChangedAction As Action(Of Boolean?)

        Public Sub New(icon As String, checkAction As Action(Of Boolean?))
            MyBase.New(icon)
            checkedChangedAction = checkAction
            IsChecked = False
        End Sub

        Protected Overridable Sub OnIsCheckedChanged()
            checkedChangedAction(IsChecked)
        End Sub
    End Class
    Public MustInherit Class HamburgerItemViewModelBase
        Inherits BindableBase
        Private _navigationTargetType As Type = Nothing
        Private _content As Object = Nothing
        Private _icon As ImageSource = Nothing
        Private _placement As HamburgerMenuItemPlacement = HamburgerMenuItemPlacement.Top

        Public Property NavigationTargetType As Type
            Get
                Return _navigationTargetType
            End Get
            Set(value As Type)
                SetProperty(_navigationTargetType, value, "NavigationTargetType")
            End Set
        End Property
        Public Property Content As Object
            Get
                Return _content
            End Get
            Set(value As Object)
                SetProperty(_content, value, "Content")
            End Set
        End Property
        Public Property Icon As ImageSource
            Get
                Return _icon
            End Get
            Set(value As ImageSource)
                SetProperty(_icon, value, "Icon")
            End Set
        End Property
        Public Property Placement As HamburgerMenuItemPlacement
            Get
                Return _placement
            End Get
            Set(value As HamburgerMenuItemPlacement)
                SetProperty(_placement, value, "Placement")
            End Set
        End Property
        Public Sub New()
            Placement = HamburgerMenuItemPlacement.Top
        End Sub

        Friend Shared Function GetIconFromName(name As String) As ImageSource
            Select Case name
                Case "Folders"
                    Return DXImageExtension.CreateImageSource("folder", palette:=IconPalette.Neutral)
                Case "ThemeSelector"
                    Return DXImageExtension.CreateImageSource("color_palette", palette:=IconPalette.Neutral)
                Case Else
                    Return Nothing
            End Select
        End Function
    End Class
    Public MustInherit Class HamburgerSubMenuItemViewModelBase
        Inherits HamburgerItemViewModelBase
        Private _moreButtonVisibilityMode As HamburgerSubMenuMoreButtonVisibility = HamburgerSubMenuMoreButtonVisibility.Auto
        Private _isStandaloneSelectionItemMode As Boolean = True

        Public Property MoreButtonVisibilityMode As HamburgerSubMenuMoreButtonVisibility
            Get
                Return _moreButtonVisibilityMode
            End Get
            Set(value As HamburgerSubMenuMoreButtonVisibility)
                SetProperty(_moreButtonVisibilityMode, value, "MoreButtonVisibilityMode")
            End Set
        End Property
        Public Property IsStandaloneSelectionItemMode As Boolean
            Get
                Return _isStandaloneSelectionItemMode
            End Get
            Set(value As Boolean)
                SetProperty(_isStandaloneSelectionItemMode, value, "IsStandaloneSelectionItemMode")
            End Set
        End Property

        Public Sub New()
            MyBase.New()
            MoreButtonVisibilityMode = HamburgerSubMenuMoreButtonVisibility.Auto
        End Sub
    End Class
    Public Class HamburgerSubMenuItemViewModel
        Inherits HamburgerSubMenuItemViewModelBase
        Private _items As ReadOnlyCollection(Of HamburgerSubItemViewModel)
        Public ReadOnly Property Items As ReadOnlyCollection(Of HamburgerSubItemViewModel)
            Get
                Return _items
            End Get
        End Property

        Public Sub New(content As Object, icon As String, items As IList(Of HamburgerSubItemViewModel))
            MyBase.Content = content
            MyBase.Icon = GetIconFromName(icon)
            _items = New ReadOnlyCollection(Of HamburgerSubItemViewModel)(items)
        End Sub
    End Class
    Public Class HamburgerThemeSwitcherItemViewModel
        Inherits HamburgerSubMenuItemViewModelBase
        Public Sub New(content As Object, icon As String)
            MyBase.Content = content
            MyBase.Icon = GetIconFromName(icon)
        End Sub
    End Class
    Public MustInherit Class HamburgerItemWithCommand
        Inherits HamburgerItemViewModelBase
        Private _command As ICommand = Nothing
        Private _commandParameter As Object = Nothing

        Public Property Command As ICommand
            Get
                Return _command
            End Get
            Set(value As ICommand)
                SetProperty(_command, value, "Command")
            End Set
        End Property
        Public Property CommandParameter As Object
            Get
                Return _commandParameter
            End Get
            Set(value As Object)
                SetProperty(_commandParameter, value, "CommandParameter")
            End Set
        End Property
    End Class

    Public Class HamburgerSubItemViewModel
        Inherits HamburgerItemWithCommand
        Private _rightContent As Object = Nothing
        Private _showInPreview As Boolean = True
        Private _previewContent As Object = Nothing
        Private _isSelected As Boolean = False

        Public Property RightContent As Object
            Get
                Return _rightContent
            End Get
            Set(value As Object)
                SetProperty(_rightContent, value, "RightContent")
            End Set
        End Property
        Public Property ShowInPreview As Boolean
            Get
                Return _showInPreview
            End Get
            Set(value As Boolean)
                SetProperty(_showInPreview, value, "ShowInPreview")
            End Set
        End Property
        Public Property PreviewContent As Object
            Get
                Return _previewContent
            End Get
            Set(value As Object)
                SetProperty(_previewContent, value, "PreviewContent")
            End Set
        End Property

        Public Property IsSelected As Boolean
            Get
                Return _isSelected
            End Get
            Set(value As Boolean)
                SetProperty(_isSelected, value, "IsSelected")
            End Set
        End Property

        Public Sub New(content As Object, rightContent As Object, navigationTargetType As Type, showInPreview As Boolean, parentViewModel As Object)
            MyBase.Content = content
            Me.RightContent = rightContent
            MyBase.NavigationTargetType = navigationTargetType
            Me.ShowInPreview = showInPreview
        End Sub
    End Class
    Public Class HamburgerLinkItemViewModel
        Inherits HamburgerItemViewModelBase
        Private _navigationUri As Uri = Nothing

        Public Property NavigationUri As Uri
            Get
                Return _navigationUri
            End Get
            Set(value As Uri)
                SetProperty(_navigationUri, value, "NavigationUri")
            End Set
        End Property

        Public Sub New(content As Object, navigationUri As Uri)
            MyBase.Content = content
            Me.NavigationUri = navigationUri
        End Sub
    End Class
    Public Class HamburgerNavigationItemViewModel
        Inherits HamburgerItemWithCommand
        Private _hideMenuWhenSelected As Boolean = False
        Private _selectOnClick As Boolean = True

        Public Property HideMenuWhenSelected As Boolean
            Get
                Return _hideMenuWhenSelected
            End Get
            Set(value As Boolean)
                SetProperty(_hideMenuWhenSelected, value, "HideMenuWhenSelected")
            End Set
        End Property
        Public Property SelectOnClick As Boolean
            Get
                Return _selectOnClick
            End Get
            Set(value As Boolean)
                SetProperty(_selectOnClick, value, "SelectOnClick")
            End Set
        End Property

        Public Sub New(content As Object, icon As String, navigationTargetType As Type, Optional command As ICommand = Nothing)
            MyBase.Content = content
            MyBase.Icon = GetIconFromName(icon)
            MyBase.NavigationTargetType = navigationTargetType
            MyBase.Command = command
        End Sub
    End Class
#End Region
#Region "MainViewModel"
    <POCOViewModel>
    Public Class HamburgerMenuDemoViewModel
        Private _Items As System.Collections.ObjectModel.ReadOnlyCollection(Of WindowsUIDemo.HamburgerItemViewModelBase), _BottomBarItems As System.Collections.ObjectModel.ReadOnlyCollection(Of WindowsUIDemo.BottomBarItemViewModelBase), _CompactFilterItems As System.Collections.ObjectModel.ObservableCollection(Of DevExpress.Xpf.Grid.CompactModeFilterItem)
        Public Overridable Property FocusedRow As Message
        Public Overridable Property MailFilter As String
        Public Overridable Property Header As String
        Public Overridable Property DateColumnHeader As String
        Public Overridable Property ShowMenuOnEmptySpaceBarClick As Boolean
        Public Overridable Property AvailableViewStates As HamburgerMenuAvailableViewStates
        Public Overridable Property IsFlyoutViewStateEnabled As Boolean
        Public Overridable Property IsOverlayViewStateEnabled As Boolean
        Public Overridable Property IsInlineViewStateEnabled As Boolean
        Public Overridable Property ShowRevealHighlightEffect As Boolean

        Public ReadOnly Property Data As IEnumerable(Of Message)
            Get
                Return Messages
            End Get
        End Property

        Public Property Items As ReadOnlyCollection(Of HamburgerItemViewModelBase)
            Get
                Return _Items
            End Get
            Private Set(value As ReadOnlyCollection(Of HamburgerItemViewModelBase))
                _Items = value
            End Set
        End Property

        Public Property BottomBarItems As ReadOnlyCollection(Of BottomBarItemViewModelBase)
            Get
                Return _BottomBarItems
            End Get
            Private Set(value As ReadOnlyCollection(Of BottomBarItemViewModelBase))
                _BottomBarItems = value
            End Set
        End Property

        Public Property CompactFilterItems As ObservableCollection(Of CompactModeFilterItem)
            Get
                Return _CompactFilterItems
            End Get
            Private Set(value As ObservableCollection(Of CompactModeFilterItem))
                _CompactFilterItems = value
            End Set
        End Property

        Public Sub New()
            ShowMenuOnEmptySpaceBarClick = True
            IsInlineViewStateEnabled = True
            IsOverlayViewStateEnabled = True
            IsFlyoutViewStateEnabled = True
            ShowRevealHighlightEffect = True
            CompactFilterItems = New ObservableCollection(Of CompactModeFilterItem)() From {
                    New CompactModeFilterItem() With {
                    .DisplayValue = "All"
                },
                    New CompactModeFilterItem() With {
                    .DisplayValue = "Unread",
                    .EditValue = "[IsUnread] = True"
                }
            }
            Items = New ReadOnlyCollection(Of HamburgerItemViewModelBase)(CreateMenuItems())
            BottomBarItems = New ReadOnlyCollection(Of BottomBarItemViewModelBase)(CreateBottomBarItems())
            If Data IsNot Nothing AndAlso Data.Any() Then FocusedRow = Data.First()
            UpdateMailFilter(MailType.Inbox)
        End Sub
        Private Function CreateBottomBarItems() As IList(Of BottomBarItemViewModelBase)
            Return New List(Of BottomBarItemViewModelBase)()
        End Function
        Private Sub UpdateMailFilter(mailType As MailType)
            MailFilter = "[MailType] = '" & mailType.ToString() & "'"
            Select Case mailType
                Case MailType.Deleted
                    DateColumnHeader = "Deleted"
                    Header = "Trash"
                Case MailType.Sent
                    DateColumnHeader = "Sent"
                    Header = "Sent"
                Case MailType.Draft
                    DateColumnHeader = "Created"
                    Header = "Drafts"
                Case Else
                    DateColumnHeader = "Received"
                    Header = "Inbox"
            End Select
            If CompactFilterItems IsNot Nothing Then
                Enumerable.First(CompactFilterItems).EditValue = MailFilter
                CompactFilterItems(1).EditValue = MailFilter & " And [IsUnread] = True"
            End If
            If Data IsNot Nothing AndAlso Data.Any() Then FocusedRow = Data.First(Function(p) p.MailType = mailType)
        End Sub
        Private Function GetMailCountByType(type As MailType) As Integer
            Return Data.Count(Function(p) p.MailType = type)
        End Function
        Private Function CreateMenuItems() As IList(Of HamburgerItemViewModelBase)
            Dim command = New DelegateCommand(Of MailType)(Sub(t) UpdateMailFilter(t))
            Dim subItems = New List(Of HamburgerSubItemViewModel)() From {
                New HamburgerSubItemViewModel("Inbox", GetMailCountByType(MailType.Inbox), Nothing, True, Me) With {
                    .Command = command,
                    .CommandParameter = MailType.Inbox,
                    .IsSelected = True
                },
                New HamburgerSubItemViewModel("Drafts", GetMailCountByType(MailType.Draft), Nothing, True, Me) With {
                    .Command = command,
                    .CommandParameter = MailType.Draft
                },
                New HamburgerSubItemViewModel("Sent", GetMailCountByType(MailType.Sent), Nothing, True, Me) With {
                    .Command = command,
                    .CommandParameter = MailType.Sent
                },
                New HamburgerSubItemViewModel("Trash", GetMailCountByType(MailType.Deleted), Nothing, False, Me) With {
                    .Command = command,
                    .CommandParameter = MailType.Deleted
                }
            }
            Dim items = New List(Of HamburgerItemViewModelBase)() From {
                New HamburgerSubMenuItemViewModel("Folders", "Folders", subItems),
                New HamburgerLinkItemViewModel("Additional Information", New Uri("https://documentation.devexpress.com/")) With {
                    .Placement = HamburgerMenuItemPlacement.Bottom
                },
                New HamburgerThemeSwitcherItemViewModel("Color Scheme", "ThemeSelector") With {
                    .IsStandaloneSelectionItemMode = True,
                    .MoreButtonVisibilityMode = HamburgerSubMenuMoreButtonVisibility.Hidden
                }
            }
            Return items
        End Function

        Protected Sub OnIsFlyoutViewStateEnabledChanged(oldValue As Boolean)
            If Not IsFlyoutViewStateEnabled AndAlso IsAvailableViewStateEmpty() Then
                IsFlyoutViewStateEnabled = True
                Return
            End If
            UpdateAvailableViewState()
        End Sub
        Protected Sub OnIsOverlayViewStateEnabledChanged(oldValue As Boolean)
            If Not IsOverlayViewStateEnabled AndAlso IsAvailableViewStateEmpty() Then
                IsOverlayViewStateEnabled = True
                Return
            End If
            UpdateAvailableViewState()
        End Sub
        Protected Sub OnIsInlineViewStateEnabledChanged(oldValue As Boolean)
            If Not IsInlineViewStateEnabled AndAlso IsAvailableViewStateEmpty() Then
                IsInlineViewStateEnabled = True
                Return
            End If
            UpdateAvailableViewState()
        End Sub
        Private Function IsAvailableViewStateEmpty() As Boolean
            Return Not IsInlineViewStateEnabled AndAlso Not IsOverlayViewStateEnabled AndAlso Not IsFlyoutViewStateEnabled
        End Function
        Private Sub UpdateAvailableViewState()
            Dim state As HamburgerMenuAvailableViewStates = 0
            If IsInlineViewStateEnabled Then state = state Or HamburgerMenuAvailableViewStates.Inline
            If IsOverlayViewStateEnabled Then state = state Or HamburgerMenuAvailableViewStates.Overlay
            If IsFlyoutViewStateEnabled Then state = state Or HamburgerMenuAvailableViewStates.Flyout
            AvailableViewStates = state
        End Sub
    End Class
#End Region

End Namespace
