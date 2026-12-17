namespace AIDemo {
    public partial class AIChatResourcesModule {
        public AIChatResourcesModule() {
            InitializeComponent();
            MainWindow.CommonRibbon.ChatControl = aiChatControl;

            aiChatControl.ChatResources = AIChatResourcesDataProvider.GetData();
        }
    }
}
