// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace LinkLaunderer.WinUI
{
    using LinkLaunderer.Lib;
    using Microsoft.UI.Xaml;
    using Microsoft.Windows.AppLifecycle;
    using Windows.ApplicationModel.Activation;
    using Windows.ApplicationModel.DataTransfer.ShareTarget;
    using DataPackageView = Windows.ApplicationModel.DataTransfer.DataPackageView;
    using LaunchActivatedEventArgs = Microsoft.UI.Xaml.LaunchActivatedEventArgs;
    using StandardDataFormats = Windows.ApplicationModel.DataTransfer.StandardDataFormats;

    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : MauiWinUIApplication
    {
        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            this.InitializeComponent();
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

        /// <inheritdoc/>
        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            base.OnLaunched(args);

            AppActivationArguments? activation = AppInstance.GetCurrent().GetActivatedEventArgs();
            if (activation is { Kind: ExtendedActivationKind.ShareTarget, Data: ShareTargetActivatedEventArgs shareTargetArgs })
            {
                _ = this.HandleSharedLinkAsync(shareTargetArgs.ShareOperation);
            }
        }

        /// <summary>
        /// Launders the link the user shared through the Windows share sheet, then applies the same
        /// clipboard and share-dialog options as the Android share activity.
        /// </summary>
        private async Task HandleSharedLinkAsync(ShareOperation shareOperation)
        {
            try
            {
                shareOperation.ReportStarted();

                string? sharedText = await GetSharedTextAsync(shareOperation.Data);

                if (string.IsNullOrWhiteSpace(sharedText))
                {
                    shareOperation.ReportError("The shared content did not include a link.");
                    return;
                }

                LinkProcessorOptions options = LinkProcessorOptions.LoadFromPreferences();

                using (LinkProcessor linkProcessor = new(options))
                {
                    Uri launderedUri = await linkProcessor.Process(sharedText);
                    string launderedLink = launderedUri.ToString();

                    if (options.CopyToClipboard)
                    {
                        await Clipboard.Default.SetTextAsync(launderedLink);
                    }

                    if (options.ShowShareDialog)
                    {
                        await Share.Default.RequestAsync(new ShareTextRequest
                        {
                            Text = launderedLink,
                        });
                    }
                }

                shareOperation.ReportCompleted();
            }
            catch (Exception ex)
            {
                shareOperation.ReportError($"Could not launder the shared link: {ex.Message}");
            }
        }

        /// <summary>
        /// Reads the shared text, web link, or URI, preferring text and then web links before
        /// falling back to a raw URI.
        /// </summary>
        private static async Task<string?> GetSharedTextAsync(DataPackageView data)
        {
            if (data.Contains(StandardDataFormats.Text))
            {
                string text = await data.GetTextAsync();
                if (!string.IsNullOrWhiteSpace(text))
                {
                    return text;
                }
            }

            if (data.Contains(StandardDataFormats.WebLink))
            {
                Uri? webLink = await data.GetWebLinkAsync();
                if (webLink is not null)
                {
                    return webLink.AbsoluteUri;
                }
            }

            if (data.Contains(StandardDataFormats.Uri))
            {
                Uri? uri = await data.GetUriAsync();
                if (uri is not null)
                {
                    return uri.AbsoluteUri;
                }
            }

            return null;
        }
    }

}
