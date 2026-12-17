using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CommonDemo.Helpers;
using DevExpress.Data.Utils;
using DevExpress.IconLibrary;
using DevExpress.Mvvm;
using DevExpress.Mvvm.Native;
using DevExpress.Mvvm.POCO;
using DevExpress.Mvvm.UI;
using DevExpress.Xpf.Navigation.Internal;

namespace ControlsDemo {
    public class TileNavViewLocator : ViewLocator {
        public TileNavViewLocator()
            : base(typeof(TileNavViewLocator).Assembly) {
        }
    }

    public class TileNavBaseViewModel : ViewModelBase {
        private ObservableCollection<TileNavBaseItemViewModel> _Actions;
        private ObservableCollection<TileNavBaseItemViewModel> _Categories;
        TileNavBaseItemViewModel Selected;

        public TileNavBaseViewModel() {
            Messenger.Default.Register<NavigationMessage>(this, OnNavigationMessage);
            _Categories = new ObservableCollection<TileNavBaseItemViewModel>(TileNavBaseViewModelDataProvider.CreateCategories());
            _Actions = new ObservableCollection<TileNavBaseItemViewModel>(TileNavBaseViewModelDataProvider.CreateActions());
            BackCommand = DelegateCommandFactory.Create(OnBackCommand, CanBackCommand);
            ViewUnloadedCommand = new DelegateCommand(OnViewUnloaded);
        }

        public ObservableCollection<TileNavBaseItemViewModel> Actions {
            get { return _Actions; }
        }
        public ICommand BackCommand { get; private set; }
        public ObservableCollection<TileNavBaseItemViewModel> Categories {
            get { return _Categories; }
        }
        public ICommand ViewUnloadedCommand { get; private set; }
        INavigationService NavigationService { get { return ServiceContainer.GetService<INavigationService>(); } }

        protected virtual void OnNavigationMessage(NavigationMessage message) {
            switch(message.MessageType) {
                case NavigationMessageType.New:
                    TileNavBaseItemViewModel vm = message.Source as TileNavBaseItemViewModel;
                    if(vm != null && vm.IsSelected) {
                        NavigationService.Navigate("TileNavDetailsView", vm);
                        if(Selected != null) Selected.IsSelected = false;
                        Selected = vm;
                    }
                    break;
                case NavigationMessageType.Back:
                    OnBackCommand();
                    break;
            }
        }
        protected virtual void OnViewUnloaded() {
            Messenger.Default.Unregister<NavigationMessage>(this, OnNavigationMessage);
        }
        bool CanBackCommand() {
            return NavigationService != null && NavigationService.CanGoBack;
        }
        void OnBackCommand() {
            if(NavigationService.CanGoBack) {
                NavigationService.GoBack();
                if(Selected != null)
                    Selected.IsSelected = false;
                Selected = null;
            }
        }
    }
    public class TileNavBaseItemViewModel {
        protected TileNavBaseItemViewModel() {
            Items = new ObservableCollection<TileNavBaseItemViewModel>();
            BackCommand = DelegateCommandFactory.Create(OnBackCommand);
            ShowNotificationCommand = DelegateCommandFactory.Create<string>(OnShowNotificationCommand);
        }

        public ICommand BackCommand { get; private set; }
        public virtual Color Color { get; set; }
        public virtual ImageSource ContentImage { get; set; }
        public virtual string DisplayName { get; set; }
        public virtual ImageSource Image { get; set; }
        public virtual bool IsSelected { get; set; }
        public ObservableCollection<TileNavBaseItemViewModel> Items { get; private set; }
        public virtual ICommand ShowNotificationCommand { get; set; }
        public TileSize Size { get; set; }

        public static TileNavBaseItemViewModel Create() {
            return ViewModelSource.Create(() => new TileNavBaseItemViewModel());
        }
        void OnBackCommand() {
            Messenger.Default.Send(new NavigationMessage(NavigationMessageType.Back));
        }
        protected void OnIsSelectedChanged() {
            if(IsSelected)
                Messenger.Default.Send(new NavigationMessage(this));
        }
        void OnShowNotificationCommand(string message) {
            Messenger.Default.Send(new NotificationMessage(DisplayName + " clicked"));
        }
    }
    static class TileNavBaseViewModelDataProvider {
        class TileIcon {
            public TileIcon(string name, IconPalette palette = IconPalette.Default) {
                Name = name;
                Palette = palette;
            }
            public string Name { get; private set; }
            public IconPalette Palette { get; private set; }
        }
        static TileIcon[] ContentImages = new TileIcon[] {
            new TileIcon("calculator")
            ,new TileIcon("format_number_percent", IconPalette.Neutral)
            ,new TileIcon("search", IconPalette.Neutral)
            ,new TileIcon("arrow_trending_up")
            ,new TileIcon("settings_gear", IconPalette.Neutral)
            ,new TileIcon("user")
            ,new TileIcon("home", IconPalette.Neutral)
        };
        static TileIcon[] ItemImages = new TileIcon[] {
            new TileIcon("document_page_add")
            ,new TileIcon("question_circle_green")
            ,new TileIcon("settings_gear", IconPalette.Neutral)
            ,new TileIcon("clipboard_content", IconPalette.Neutral)
            ,new TileIcon("merge_field_insert")
            ,new TileIcon("document_lock")
            ,new TileIcon("text_replace")
            ,new TileIcon("money")
            ,new TileIcon("page_multiple_3", IconPalette.Neutral)
            ,new TileIcon("timeline_clock")
            ,new TileIcon("comment_next")
            ,new TileIcon("comment_new")
            ,new TileIcon("folder_open")
            ,new TileIcon("clipboard_content", IconPalette.Neutral)
            ,new TileIcon("folder_open_globe")
            ,new TileIcon("page_multiple_3", IconPalette.Neutral)
            ,new TileIcon("formatting_rule_settings")
            ,new TileIcon("mail")
            ,new TileIcon("settings_gear", IconPalette.Neutral)
            ,new TileIcon("book_information")
            ,new TileIcon("comment_previous")
            ,new TileIcon("copy", IconPalette.Neutral)
            ,new TileIcon("datasource_add")
        };
        static TileIcon[] SubItemImages = new TileIcon[] {
            new TileIcon("add_circle")
            ,new TileIcon("chart_bar_vertical_settings")
            ,new TileIcon("chart_pie")
            ,new TileIcon("paint_brush")
            ,new TileIcon("split_horizontal")
            ,new TileIcon("arrow_sync")
            ,new TileIcon("arrow_counterclockwise")
            ,new TileIcon("clipboard_paste")
            ,new TileIcon("search_incremental")
            ,new TileIcon("box_isometric")
            ,new TileIcon("money")
            ,new TileIcon("settings_gear_multiple")
            ,new TileIcon("tree_list_print_tree_lines")
            ,new TileIcon("save_page_new")
            ,new TileIcon("color_background_blue")
            ,new TileIcon("filter_funnel_yellow")
            ,new TileIcon("image")
        };
        static Color[] Colors = new Color[] { (Color)ColorConverter.ConvertFromString("#FFC3213F"), (Color)ColorConverter.ConvertFromString("#FFE65E20"),
            (Color)ColorConverter.ConvertFromString("#FFD4AF00"), (Color)ColorConverter.ConvertFromString("#FF6652A2"), (Color)ColorConverter.ConvertFromString("#FF54AF0E"),
            (Color)ColorConverter.ConvertFromString("#FF00ABDC"), (Color)ColorConverter.ConvertFromString("#FFDA8515") };

        static NonCryptographicRandom random = NonCryptographicRandom.System;

        static TileNavBaseItemViewModel CreateItem(string displayName, TileIcon[] Images, IconSize imageSize) {
            TileNavBaseItemViewModel vm = TileNavBaseItemViewModel.Create();
            vm.Do(x => {
                x.DisplayName = displayName;
                x.Color = Colors[random.Next(Colors.Length)];
                TileIcon image = Images[random.Next(Images.Length)];
                x.Image = ImagesHelper.GetIcon(image.Name, image.Palette, imageSize);
                TileIcon contentImage = ContentImages[random.Next(ContentImages.Length)];
                x.ContentImage = ImagesHelper.GetIcon(contentImage.Name, contentImage.Palette);
            });
            return vm;
        }
        public static IEnumerable<TileNavBaseItemViewModel> CreateCategories() {
            var categories = new List<TileNavBaseItemViewModel>();
            for(int i = 1; i < 6; i++) {
                TileNavBaseItemViewModel category = CreateItem(string.Format("Category {0}", i), ItemImages, IconSize.Default);
                for(int j = 1; j < 5; j++) {
                    TileNavBaseItemViewModel item = CreateItem(string.Format("Item {0}.{1}", i, j), ItemImages, IconSize.Default);
                    for(int k = 1; k < 4; k++) {
                        TileNavBaseItemViewModel subItem = CreateItem(string.Format("SubItem {0}.{1}.{2}", i, j, k), SubItemImages, IconSize.Size16);
                        item.Items.Add(subItem);
                    }
                    category.Items.Add(item);
                }
                categories.Add(category);
            }
            return categories;
        }
        public static IEnumerable<TileNavBaseItemViewModel> CreateActions() {
            var actions = new List<TileNavBaseItemViewModel>();
            for(int i = 1; i < 5; i++) {
                TileNavBaseItemViewModel action = CreateItem(string.Format("Action {0}", i), ItemImages, IconSize.Default);
                if(i < 3) action.Size = TileSize.Small;
                actions.Add(action);
            }
            return actions;
        }
    }
    public enum NavigationMessageType { New, Back }
    public sealed class NavigationMessage {
        public NavigationMessage(object source) {
            Source = source;
        }
        public NavigationMessage(NavigationMessageType messageType, object source = null)
            : this(source) {
            MessageType = messageType;
        }
        public object Source { get; private set; }
        public NavigationMessageType MessageType { get; private set; }
    }
    public sealed class NotificationMessage {
        public NotificationMessage(string source) {
            Source = source;
        }
        public string Source { get; private set; }
    }
}
