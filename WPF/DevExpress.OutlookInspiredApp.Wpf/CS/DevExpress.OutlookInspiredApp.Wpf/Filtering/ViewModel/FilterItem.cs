using System;
using System.Linq;
using System.Windows.Media;
using DevExpress.Data.Filtering;
using DevExpress.Mvvm.POCO;
using DevExpress.Xpf.Core;

namespace DevExpress.DevAV.ViewModels {
    public class FilterItem {
        public static FilterItem Create(int entitiesCount, string name, CriteriaOperator filterCriteria, string imageUri, IFilterTreeViewModel filterTreeViewModel, BadgeKind badgeKind = BadgeKind.Information) {
            return ViewModelSource.Create(() => new FilterItem(entitiesCount, name, filterCriteria, imageUri, filterTreeViewModel, badgeKind));
        }

        protected FilterItem(int entitiesCount, string name, CriteriaOperator filterCriteria, string imageUri, IFilterTreeViewModel filterTreeViewModel, BadgeKind badgeKind) {
            this.Name = name;
            this.FilterCriteria = filterCriteria;
            this.ImageUri = imageUri;
            this.BadgeKind = badgeKind;
            this.FilterTreeViewModel = filterTreeViewModel;
            Update(entitiesCount);
        }

        public virtual string Name { get; set; }

        public virtual CriteriaOperator FilterCriteria { get; set; }

        public virtual int EntitiesCount { get; protected set; }

        public virtual string DisplayText { get; protected set; }

        public virtual string ImageUri { get; protected set; }

        public virtual ImageSource ImageSource { get; protected set; }

        public virtual BadgeKind BadgeKind { get; protected set; }

        public IFilterTreeViewModel FilterTreeViewModel { get; protected set; }

        public bool IsCustomFilter {
            get {
                if(this.IsInDesignMode())
                    return false;
                var customCategory = FilterTreeViewModel.Categories.FirstOrDefault(x => x.IsCustom);
                return customCategory == null ? false : customCategory.FilterItems.Contains(this);
            }
        }

        public void Update(int entitiesCount) {
            this.EntitiesCount = entitiesCount;
            DisplayText = string.Format("{0} ({1})", Name, entitiesCount);
            if(!string.IsNullOrEmpty(ImageUri))
               ImageSource = (ImageSource)new SvgImageSourceExtension() { Uri = new Uri(string.Format(@"pack://application:,,,/DevExpress.OutlookInspiredApp.Wpf;component/{0}", ImageUri)), Size = new System.Windows.Size(16, 16) }.ProvideValue(null);
        }

        public FilterItem Clone() {
            return FilterItem.Create(EntitiesCount, Name, FilterCriteria, ImageUri, FilterTreeViewModel, BadgeKind);
        }
        public FilterItem Clone(string name, string imageUri) {
            return FilterItem.Create(EntitiesCount, name, FilterCriteria, imageUri, FilterTreeViewModel, BadgeKind);
        }

        protected virtual void OnNameChanged() {
            Update(EntitiesCount);
        }
    }
}
