using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using DevExpress.AIIntegration.Wpf.Reporting;
using DevExpress.Mvvm.UI.Interactivity;
using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Bars.Native;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Core.Internal;
using DevExpress.Xpf.Core.Native;
using DevExpress.Xpf.DemoBase.Helpers;
using DevExpress.Xpf.Reports.UserDesigner;
using DevExpress.Xpf.Reports.UserDesigner.Native;
using DevExpress.Xpf.Ribbon;
using ReportWpfDemo.AIOperations;

namespace ReportWpfDemo {

    public partial class AIIntegrationReportDesigner {
        static readonly string[] PredefinedPaletteNames = typeof(PredefinedThemePalettes)
            .GetProperties(BindingFlags.Static | BindingFlags.Public)
            .Where(x => x.PropertyType == typeof(PredefinedThemePalette))
            .Select(x => ((PredefinedThemePalette)x.GetValue(null)).Name)
            .ToArray();

        public List<StartScreenItem> FeatureItems { get; }
        const int MaxGuideWaitAttempts = 20;
        bool isGuideShown = false;
        StartScreenItem wizardItem;
        StartScreenItem localizationItem;
        StartScreenItem modificationItem;
        StartScreenItem testDataSourceItem;
        StartScreenItem expressionItem;
        StartScreenItem troubleshooterItem;
        StartScreenItem optimizerItem;

        static AIIntegrationReportDesigner() {
            AIServicesRegistration.RegisterIfNeeded();
        }
        public AIIntegrationReportDesigner() {
            WarningText = Properties.Resources.EndpointWarning;
            FeatureItems = CreateStartScreenItems();

            InitializeComponent();
        }

        StartScreenItem CreateStartScreenItem(string title, string imageName, string description, string link) {
            return new StartScreenItem() {
                Title = title,
                GuideImageName = imageName,
                Description = description,
                Link = link
            };
        }

        static ImageSource GetGuideImage(StartScreenItem item, bool isDark) {
            string suffix = isDark ? "GuideDark" : "Guide";
            var image = new BitmapImage(new Uri($"pack://application:,,,/Resources/AIReports/{item.GuideImageName}{suffix}.png"));
            image.Freeze();
            return image;
        }

        static bool IsDarkTheme(DependencyObject element) {
            string name = CommonThemeHelper.GetTreeWalkerThemeName(element);
            if(string.IsNullOrEmpty(name))
                return false;
            if(name == Theme.Office2019HighContrast.Name || name == Theme.Office2019HighContrastTouch.Name)
                return true;
            if(name.Contains("System"))
                return WindowsThemeHelper.Instance.AppMode == WindowsAppMode.Dark;
            if(name == Theme.Office2013DarkGray.Name || name == Theme.Office2013DarkGrayTouch.Name || name == Theme.Office2007Black.Name)
                return false;
            string palette = PredefinedPaletteNames.FirstOrDefault(x => name.StartsWith(x, StringComparison.Ordinal));
            if(palette != null)
                name = name.Substring(palette.Length);
            return name.Contains("Dark") || name.Contains("Black");
        }

        List<StartScreenItem> CreateStartScreenItems() {
            var startScreenItems = new List<StartScreenItem>();

            localizationItem = CreateStartScreenItem("Localization", "AILocalization", "Use AI-powered localization to translate report content to a different language with a single click.", "https://docs.devexpress.com/XtraReports/405605/ai-powered-functionality/desktop-reporting/ai-powered-report-localization-wpf-report-designer?v=26.1");
            wizardItem = CreateStartScreenItem("Report Creation", "AIReportWizard", "Run the Report Wizard to generate a new report layout based on a natural language prompt.", "https://docs.devexpress.com/XtraReports/405625/ai-powered-functionality/desktop-reporting/prompt-to-report-in-wpf-report-designer?v=26.1");
            modificationItem = CreateStartScreenItem("Report Modification", "AIModificationChat", "Chat with an AI Assistant to make adjustments to your report layout (available for .NET 8+).", "https://docs.devexpress.com/XtraReports/405702/ai-powered-functionality/desktop-reporting");
            testDataSourceItem = CreateStartScreenItem("Test Data Preview", "AITestData", "Generate test data with AI to preview reports without connecting to a live data source.", "https://docs.devexpress.com/XtraReports/405567/ai-powered-functionality/desktop-reporting/preview-reports-with-ai-generated-test-data-wpf-report-designer?v=26.1");
            expressionItem = CreateStartScreenItem("Prompt-to-Expression", "AIExpression", "Generate a data binding expression or a filter condition based on a natural language prompt.", "https://docs.devexpress.com/XtraReports/405777/ai-powered-functionality/desktop-reporting/generate-expressions-from-prompts-wpf-report-designer?v=26.1");
            troubleshooterItem = CreateStartScreenItem("Report Troubleshooting", "AITroubleshooter", "Use an AI Assistant to troubleshoot report design-related issues: apply fixes automatically or review suggestions manually.", "https://docs.devexpress.com/XtraReports/405702/ai-powered-functionality/desktop-reporting");
            optimizerItem = CreateStartScreenItem("Report Optimization", "AIOptimizer", "Use an AI Assistant to optimize report design and generate cleaner, more consistent layouts (with fewer redundant elements and styles).", troubleshooterItem.Link);

            startScreenItems.Add(wizardItem);
            startScreenItems.Add(localizationItem);
            startScreenItems.Add(modificationItem);
            startScreenItems.Add(testDataSourceItem);
            startScreenItems.Add(expressionItem);
            startScreenItems.Add(troubleshooterItem);
            startScreenItems.Add(optimizerItem);

            return startScreenItems;
        }

        void OnDesignerLoaded(object sender, RoutedEventArgs args) {
            SplashScreenManager.CloseAll();
            ReportDesigner designer = sender as ReportDesigner;
            if(designer == null)
                return;

            XRScrollViewer scroll = TreeHelper.GetChild<XRScrollViewer>(designer, x => x.Name == "ScrollViewer");
            if(scroll == null)
                return;
            var topMargin = designer.ActiveDocument.Report.Bands[DevExpress.XtraReports.UI.BandKind.TopMargin];
            var topMarginItem = designer.ActiveDocument.ReportModel.Factory.GetModel(topMargin);
            var point = new Point(topMarginItem.RenderSize.Width / 2, topMarginItem.Position.Y - 150);
            designer.ActiveDocument.Diagram.ScrollToPoint(point, verticalAlignment: VerticalAlignment.Top);
            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() => ShowGuide(designer, 0)));
        }

#if NET
        static DevExpress.Xpf.Docking.LayoutPanel FindAssistantPanel(ReportDesigner designer) {
            var panel = TreeHelper.GetChild<DevExpress.Xpf.Docking.LayoutPanel>(designer, x => x.Name == "PART_AIReportAssistantPanel");
            return panel != null && panel.IsVisible && panel.ActualWidth > 0 ? panel : null;
        }
#endif

        void ShowGuide(ReportDesigner designer, int attempt) {
            var guideAdorner = new GuideAdorner(designer);
            if(isGuideShown)
                return;

            if(guideAdorner.IsRunning) {
                guideAdorner.UpdateGeometry();
                return;
            }

            ToggleButton smartTagButton = TreeHelper.GetChild<ToggleButton>(designer, x => x.Name == "SmartTagButton");
            ToggleButton aiSmartTagButton = TreeHelper.GetChild<ToggleButton>(designer, x => x.Name == "AISmartTagButton");
            var ribbonPageHeader = TreeHelper.GetChild<RibbonPageHeaderLinksControl>(designer);
            if(ribbonPageHeader.Items.Count < 2)
                return;
            BarItemLinkInfo testDataSourceButton = ribbonPageHeader.Items[2] as BarItemLinkInfo;
            BarItemLinkInfo newReportButton = TreeHelper.GetChild<BarItemLinkInfo>(designer, x => x.LinkControl?.ActualContent?.ToString() == "New Report");
#if NET
            var assistantPanel = FindAssistantPanel(designer);
            if(assistantPanel == null && attempt < MaxGuideWaitAttempts) {
                Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() => { if(designer.IsLoaded) ShowGuide(designer, attempt + 1); }));
                return;
            }
#endif

            var adornerLayer = AdornerLayer.GetAdornerLayer(designer);
            adornerLayer?.Add(guideAdorner);

            bool isDark = IsDarkTheme(designer);

            guideAdorner.AddStep(new GuideAdorner.GuideStep {
                Target = designer,
                FillTarget = true,
                Image = GetGuideImage(wizardItem, isDark),
                Title = wizardItem.Title,
                Description = wizardItem.Description
            });

            guideAdorner.AddStep(new GuideAdorner.GuideStep {
                Target = smartTagButton,
                Image = GetGuideImage(localizationItem, isDark),
                Title = localizationItem.Title,
                Description = localizationItem.Description
            });

            guideAdorner.AddStep(new GuideAdorner.GuideStep {
                Target = testDataSourceButton,
                Image = GetGuideImage(testDataSourceItem, isDark),
                Title = testDataSourceItem.Title,
                Description = testDataSourceItem.Description
            });

            guideAdorner.AddStep(new GuideAdorner.GuideStep {
                Target = designer,
                FillTarget = true,
                Image = GetGuideImage(expressionItem, isDark),
                Title = expressionItem.Title,
                Description = expressionItem.Description
            });

            guideAdorner.AddStep(new GuideAdorner.GuideStep {
                Target = aiSmartTagButton,
                Image = GetGuideImage(troubleshooterItem, isDark),
                Title = "Troubleshooter",
                Description = "An AI assistant can detect report layout issues. Review and apply suggested fixes."
            });

            guideAdorner.AddStep(new GuideAdorner.GuideStep {
                Target = aiSmartTagButton,
                Image = GetGuideImage(optimizerItem, isDark),
                Title = "Optimizer",
                Description = "An AI assistant can improve report structure and formatting."
            });
#if NET
            guideAdorner.AddStep(new GuideAdorner.GuideStep {
                Target = assistantPanel,
                Image = GetGuideImage(modificationItem, isDark),
                Title = modificationItem.Title,
                Description = "Chat with an AI Assistant to make adjustments to your report layout."
            });
#endif

            guideAdorner.Start();

            EventHandler handler = null;
            handler = (s, a) => {
                guideAdorner.Closed -= handler;
                adornerLayer?.Remove(guideAdorner);
                isGuideShown = true;
            };
            guideAdorner.Closed += handler;
        }

        void ButtonBase_OnClick(object sender, RoutedEventArgs e) {
            ThemedWindow designerWindow = new ThemedWindow() { WindowState = WindowState.Maximized };
            ReportDesigner designer = new ReportDesigner();
            designer.DocumentSource = new XtraReportsDemos.NorthwindTraders.InvoiceReport();

            designerWindow.Content = designer;

            BehaviorCollection behaviors = Interaction.GetBehaviors(designer);
            behaviors.Add(new ReportTestDataSourceBehavior() { Temperature = 1 });
            behaviors.Add(new ReportLocalizationBehavior());
            behaviors.Add(new ReportPromptToReportBehavior() { Temperature = 1 });
            behaviors.Add(new ReportPromptToExpressionBehavior() { Temperature = 1 });
            behaviors.Add(new ReportDesignTroubleshooterBehavior() { Temperature = 1 });
            behaviors.Add(new ReportDesignOptimizerBehavior() { Temperature = 1 });
#if NET
            behaviors.Add(new ReportModifyBehavior() { Temperature = 1 });
#endif
            designer.Loaded += OnDesignerLoaded;
            var waitIndicator = SplashScreenManager.CreateWaitIndicator();
            waitIndicator.Show(owner: this, startupLocation: WindowStartupLocation.CenterOwner);
            designerWindow.ShowDialog();
            designer.Loaded -= OnDesignerLoaded;
            isGuideShown = false;
        }
    }

    public class StartScreenItem {
        public string Title { get; set; }
        public string GuideImageName { get; set; }
        public string Description { get; set; }
        public string Link { get; set; }
    }
}
