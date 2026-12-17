using System.Windows;
using System.Windows.Controls;
using DevExpress.AIIntegration.Wpf.Chat;
using DevExpress.Xpf.Bars;

namespace AIDemo {
    
    public partial class ChatRibbonControl : UserControl {
        public static readonly DependencyProperty ChatControlProperty =
            DependencyProperty.Register(nameof(ChatControl), typeof(AIChatControl), typeof(ChatRibbonControl), new PropertyMetadata(null));

        public ChatRibbonControl() {
            InitializeComponent();
        }

        public AIChatControl ChatControl {
            get { return (AIChatControl)GetValue(ChatControlProperty); }
            set { SetValue(ChatControlProperty, value); }
        }

        void OnClearChatItemClick(object sender, ItemClickEventArgs e) {
            ChatControl?.ClearMessages();
        }
    }
}
