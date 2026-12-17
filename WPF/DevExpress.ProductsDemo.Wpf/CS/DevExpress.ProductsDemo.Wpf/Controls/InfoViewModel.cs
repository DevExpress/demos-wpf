using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using DevExpress.Xpf;
using DevExpress.Mvvm;
using DevExpress.Utils;

namespace ProductsDemo {
    public class InfoViewModel : BindableBase {
        AboutInfo aboutInfo;
        ICommand showHelpCommand;
        ICommand showGettingStartedCommand;
        ICommand showBuyNowCommand;

        public AboutInfo AboutInfo {
            get {
                if(aboutInfo == null) {
                    aboutInfo = new AboutInfo();
                    var details = DevExpress.Internal.Licenses.LicenseDetails.Default;
                    var kind = DevExpress.Utils.About.ProductKind.DXperienceWPF;
                    aboutInfo.LicenseState = details.IsExpired(kind) ? LicenseState.TrialExpired : !details.HasLicense(kind) ? LicenseState.Trial : LicenseState.Licensed;
                    
                    aboutInfo.ProductPlatform = "Build Your Own Office";
                    aboutInfo.RegistrationCode = WpfSerialNumberProvider.GetSerial();
                }
                return aboutInfo;
            }
        }
        public void ShowHelp() {
            DevExpress.Xpf.Core.DocumentPresenter.OpenLink(AssemblyInfo.DXLinkGetSupport);
        }
        public void ShowGettingStarted() {
            DevExpress.Xpf.Core.DocumentPresenter.OpenLink("https://go.devexpress.com/Demo_GetStarted_WPF.aspx");
        }
        public void ShowBuyNow() {
            DevExpress.Xpf.Core.DocumentPresenter.OpenLink("https://go.devexpress.com/Demo_Subscriptions_Buy.aspx");
        }
        public ICommand ShowHelpCommand {
            get {
                if(showHelpCommand == null)
                    showHelpCommand = new DelegateCommand(ShowHelp, false);
                return showHelpCommand;
            }
        }
        public ICommand ShowGettingStartedCommand {
            get {
                if(showGettingStartedCommand == null)
                    showGettingStartedCommand = new DelegateCommand(ShowGettingStarted, false);
                return showGettingStartedCommand;
            }
        }
        public ICommand ShowBuyNowCommand {
            get {
                if(showBuyNowCommand == null)
                    showBuyNowCommand = new DelegateCommand(ShowBuyNow, false);
                return showBuyNowCommand;
            }
        }
    }
}
