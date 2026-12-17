using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.Xpf.Core;

namespace DevExpress.DevAV.ViewModels {
    public class FilterInfo {
        public string Name { get; set; }
        public string FilterCriteria { get; set; }
        public string ImageUri { get; set; }
        [DefaultValue(BadgeKind.Information)]
        public BadgeKind BadgeKind { get; set; } = BadgeKind.Information;
    }

    public class FilterInfoList : List<FilterInfo> {
        public FilterInfoList() { }
        public FilterInfoList(IEnumerable<FilterInfo> filters)
            : base(filters) {
        }
    }
}
