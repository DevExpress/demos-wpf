Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Reflection
Imports System.Windows
Imports System.Windows.Controls.Primitives
Imports System.Windows.Media
Imports System.Windows.Media.Imaging
Imports System.Windows.Threading
Imports DevExpress.AIIntegration.Wpf.Reporting
Imports DevExpress.Mvvm.UI.Interactivity
Imports DevExpress.Xpf.Bars
Imports DevExpress.Xpf.Bars.Native
Imports DevExpress.Xpf.Core
Imports DevExpress.Xpf.Core.Internal
Imports DevExpress.Xpf.Core.Native
Imports DevExpress.Xpf.DemoBase.Helpers
Imports DevExpress.Xpf.Reports.UserDesigner
Imports DevExpress.Xpf.Reports.UserDesigner.Native
Imports DevExpress.Xpf.Ribbon
Imports ReportWpfDemo.AIOperations

Namespace ReportWpfDemo

    Public Partial Class AIIntegrationReportDesigner
        Private Shared ReadOnly PredefinedPaletteNames As String() = GetType(PredefinedThemePalettes).GetProperties(BindingFlags.Static Or BindingFlags.Public).Where(Function(x) x.PropertyType Is GetType(PredefinedThemePalette)).[Select](Function(x) CType(x.GetValue(Nothing), PredefinedThemePalette).Name).ToArray()

        Public ReadOnly Property FeatureItems As List(Of StartScreenItem)
        Const MaxGuideWaitAttempts As Integer = 20
        Private isGuideShown As Boolean = False
        Private wizardItem As StartScreenItem
        Private localizationItem As StartScreenItem
        Private modificationItem As StartScreenItem
        Private testDataSourceItem As StartScreenItem
        Private expressionItem As StartScreenItem
        Private troubleshooterItem As StartScreenItem
        Private optimizerItem As StartScreenItem

        Shared Sub New()
            Call RegisterIfNeeded()
        End Sub
        Public Sub New()
            WarningText = Properties.Resources.EndpointWarning
            FeatureItems = CreateStartScreenItems()

            InitializeComponent()
        End Sub

        Private Function CreateStartScreenItem(title As String, imageName As String, description As String, link As String) As StartScreenItem
            Return New StartScreenItem() With {
                .Title = title,
                .GuideImageName = imageName,
                .Description = description,
                .Link = link
            }
        End Function

        Private Shared Function GetGuideImage(item As StartScreenItem, isDark As Boolean) As ImageSource
            Dim suffix = If(isDark, "GuideDark", "Guide")
            Dim image = New BitmapImage(New Uri($"pack://application:,,,/Resources/AIReports/{item.GuideImageName}{suffix}.png"))
            image.Freeze()
            Return image
        End Function

        Private Shared Function IsDarkTheme(element As DependencyObject) As Boolean
            Dim name = CommonThemeHelper.GetTreeWalkerThemeName(element)
            If String.IsNullOrEmpty(name) Then Return False
            If Equals(name, Theme.Office2019HighContrast.Name) OrElse Equals(name, Theme.Office2019HighContrastTouch.Name) Then Return True
            If name.Contains("System") Then Return WindowsThemeHelper.Instance.AppMode = WindowsAppMode.Dark
            If Equals(name, Theme.Office2013DarkGray.Name) OrElse Equals(name, Theme.Office2013DarkGrayTouch.Name) OrElse Equals(name, Theme.Office2007Black.Name) Then Return False
            Dim palette = PredefinedPaletteNames.FirstOrDefault(Function(x) name.StartsWith(x, StringComparison.Ordinal))
            If Not Equals(palette, Nothing) Then name = name.Substring(palette.Length)
            Return name.Contains("Dark") OrElse name.Contains("Black")
        End Function

        Private Function CreateStartScreenItems() As List(Of StartScreenItem)
            Dim startScreenItems = New List(Of StartScreenItem)()

            localizationItem = CreateStartScreenItem("Localization", "AILocalization", "Use AI-powered localization to translate report content to a different language with a single click.", "https://docs.devexpress.com/XtraReports/405605/ai-powered-functionality/desktop-reporting/ai-powered-report-localization-wpf-report-designer?v=26.1")
            wizardItem = CreateStartScreenItem("Report Creation", "AIReportWizard", "Run the Report Wizard to generate a new report layout based on a natural language prompt.", "https://docs.devexpress.com/XtraReports/405625/ai-powered-functionality/desktop-reporting/prompt-to-report-in-wpf-report-designer?v=26.1")
            modificationItem = CreateStartScreenItem("Report Modification", "AIModificationChat", "Chat with an AI Assistant to make adjustments to your report layout (available for .NET 8+).", "https://docs.devexpress.com/XtraReports/405702/ai-powered-functionality/desktop-reporting")
            testDataSourceItem = CreateStartScreenItem("Test Data Preview", "AITestData", "Generate test data with AI to preview reports without connecting to a live data source.", "https://docs.devexpress.com/XtraReports/405567/ai-powered-functionality/desktop-reporting/preview-reports-with-ai-generated-test-data-wpf-report-designer?v=26.1")
            expressionItem = CreateStartScreenItem("Prompt-to-Expression", "AIExpression", "Generate a data binding expression or a filter condition based on a natural language prompt.", "https://docs.devexpress.com/XtraReports/405777/ai-powered-functionality/desktop-reporting/generate-expressions-from-prompts-wpf-report-designer?v=26.1")
            troubleshooterItem = CreateStartScreenItem("Report Troubleshooting", "AITroubleshooter", "Use an AI Assistant to troubleshoot report design-related issues: apply fixes automatically or review suggestions manually.", "https://docs.devexpress.com/XtraReports/405702/ai-powered-functionality/desktop-reporting")
            optimizerItem = CreateStartScreenItem("Report Optimization", "AIOptimizer", "Use an AI Assistant to optimize report design and generate cleaner, more consistent layouts (with fewer redundant elements and styles).", troubleshooterItem.Link)

            startScreenItems.Add(wizardItem)
            startScreenItems.Add(localizationItem)
            startScreenItems.Add(modificationItem)
            startScreenItems.Add(testDataSourceItem)
            startScreenItems.Add(expressionItem)
            startScreenItems.Add(troubleshooterItem)
            startScreenItems.Add(optimizerItem)

            Return startScreenItems
        End Function

        Private Sub OnDesignerLoaded(sender As Object, args As RoutedEventArgs)
            Call SplashScreenManager.CloseAll()
            Dim designer As ReportDesigner = TryCast(sender, ReportDesigner)
            If designer Is Nothing Then Return

            Dim scroll = TreeHelper.GetChild(Of XRScrollViewer)(designer, Function(x) Equals(x.Name, "ScrollViewer"))
            If scroll Is Nothing Then Return
            Dim topMargin = designer.ActiveDocument.Report.Bands(DevExpress.XtraReports.UI.BandKind.TopMargin)
            Dim topMarginItem = designer.ActiveDocument.ReportModel.Factory.GetModel(topMargin)
            Dim point = New Point(topMarginItem.RenderSize.Width / 2, topMarginItem.Position.Y - 150)
            designer.ActiveDocument.Diagram.ScrollToPoint(point, verticalAlignment:=VerticalAlignment.Top)
            Dispatcher.BeginInvoke(DispatcherPriority.Loaded, New Action(Sub() ShowGuide(designer, 0)))
        End Sub

#If NET
        Private Shared Function FindAssistantPanel(designer As ReportDesigner) As DevExpress.Xpf.Docking.LayoutPanel
            Dim panel = TreeHelper.GetChild(Of DevExpress.Xpf.Docking.LayoutPanel)(designer, Function(x) Equals(x.Name, "PART_AIReportAssistantPanel"))
            Return If(panel IsNot Nothing AndAlso panel.IsVisible AndAlso panel.ActualWidth > 0, panel, Nothing)
        End Function
#End If

        Private Sub ShowGuide(designer As ReportDesigner, attempt As Integer)
            Dim guideAdorner = New GuideAdorner(designer)
            If isGuideShown Then Return

            If guideAdorner.IsRunning Then
                guideAdorner.UpdateGeometry()
                Return
            End If

            Dim smartTagButton = TreeHelper.GetChild(Of ToggleButton)(designer, Function(x) Equals(x.Name, "SmartTagButton"))
            Dim aiSmartTagButton = TreeHelper.GetChild(Of ToggleButton)(designer, Function(x) Equals(x.Name, "AISmartTagButton"))
            Dim ribbonPageHeader = TreeHelper.GetChild(Of RibbonPageHeaderLinksControl)(designer)
            If ribbonPageHeader.Items.Count < 2 Then Return
            Dim testDataSourceButton As BarItemLinkInfo = TryCast(ribbonPageHeader.Items(2), BarItemLinkInfo)
            Dim newReportButton As BarItemLinkInfo = TreeHelper.GetChild(Of BarItemLinkInfo)(designer, Function(x) Equals(x.LinkControl?.ActualContent?.ToString(), "New Report"))
#If NET
            Dim assistantPanel = FindAssistantPanel(designer)
            If assistantPanel Is Nothing AndAlso attempt < MaxGuideWaitAttempts Then
                Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, New Action(Sub()
                                                                                          If designer.IsLoaded Then ShowGuide(designer, attempt + 1)
                                                                                      End Sub))
                Return
            End If
#End If

            Dim adornerLayer = Documents.AdornerLayer.GetAdornerLayer(designer)
            adornerLayer?.Add(guideAdorner)

            Dim isDark = IsDarkTheme(designer)

            guideAdorner.AddStep(New GuideAdorner.GuideStep With {
                .Target = designer,
                .FillTarget = True,
                .Image = GetGuideImage(wizardItem, isDark),
                .Title = wizardItem.Title,
                .Description = wizardItem.Description
            })

            guideAdorner.AddStep(New GuideAdorner.GuideStep With {
                .Target = smartTagButton,
                .Image = GetGuideImage(localizationItem, isDark),
                .Title = localizationItem.Title,
                .Description = localizationItem.Description
            })

            guideAdorner.AddStep(New GuideAdorner.GuideStep With {
                .Target = testDataSourceButton,
                .Image = GetGuideImage(testDataSourceItem, isDark),
                .Title = testDataSourceItem.Title,
                .Description = testDataSourceItem.Description
            })

            guideAdorner.AddStep(New GuideAdorner.GuideStep With {
                .Target = designer,
                .FillTarget = True,
                .Image = GetGuideImage(expressionItem, isDark),
                .Title = expressionItem.Title,
                .Description = expressionItem.Description
            })

            guideAdorner.AddStep(New GuideAdorner.GuideStep With {
                .Target = aiSmartTagButton,
                .Image = GetGuideImage(troubleshooterItem, isDark),
                .Title = "Troubleshooter",
                .Description = "An AI assistant can detect report layout issues. Review and apply suggested fixes."
            })

            guideAdorner.AddStep(New GuideAdorner.GuideStep With {
                .Target = aiSmartTagButton,
                .Image = GetGuideImage(optimizerItem, isDark),
                .Title = "Optimizer",
                .Description = "An AI assistant can improve report structure and formatting."
            })
#If NET
            guideAdorner.AddStep(New GuideAdorner.GuideStep With {
                .Target = assistantPanel,
                .Image = GetGuideImage(modificationItem, isDark),
                .Title = modificationItem.Title,
                .Description = "Chat with an AI Assistant to make adjustments to your report layout."
            })
#End If

            guideAdorner.Start()

            Dim handler As EventHandler = Nothing
            handler = Sub(s, a)
                          RemoveHandler guideAdorner.Closed, handler
                          adornerLayer?.Remove(guideAdorner)
                          isGuideShown = True
                      End Sub
            AddHandler guideAdorner.Closed, handler
        End Sub

        Private Sub ButtonBase_OnClick(sender As Object, e As RoutedEventArgs)
            Dim designerWindow As ThemedWindow = New ThemedWindow() With {
                .WindowState = WindowState.Maximized
            }
            Dim designer As ReportDesigner = New ReportDesigner()
            designer.DocumentSource = New XtraReportsDemos.NorthwindTraders.InvoiceReport()

            designerWindow.Content = designer

            Dim behaviors = Interaction.GetBehaviors(designer)
            behaviors.Add(New ReportTestDataSourceBehavior() With {
                .Temperature = 1
            })
            behaviors.Add(New ReportLocalizationBehavior())
            behaviors.Add(New ReportPromptToReportBehavior() With {
                .Temperature = 1
            })
            behaviors.Add(New ReportPromptToExpressionBehavior() With {
                .Temperature = 1
            })
            behaviors.Add(New ReportDesignTroubleshooterBehavior() With {
                .Temperature = 1
            })
            behaviors.Add(New ReportDesignOptimizerBehavior() With {
                .Temperature = 1
            })
#If NET
            behaviors.Add(New ReportModifyBehavior() With {
                .Temperature = 1
            })
#End If
            AddHandler designer.Loaded, AddressOf OnDesignerLoaded
            Dim waitIndicator = SplashScreenManager.CreateWaitIndicator()
            waitIndicator.Show(owner:=Me, startupLocation:=WindowStartupLocation.CenterOwner)
            designerWindow.ShowDialog()
            RemoveHandler designer.Loaded, AddressOf OnDesignerLoaded
            isGuideShown = False
        End Sub
    End Class

    Public Class StartScreenItem
        Public Property Title As String
        Public Property GuideImageName As String
        Public Property Description As String
        Public Property Link As String
    End Class
End Namespace
