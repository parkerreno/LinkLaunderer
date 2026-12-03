namespace LinkLaunderer
{
    using Android.App;
    using Android.Content;
    using Android.Content.PM;
    using Android.OS;
    using Android.Widget;
    using LinkLaunderer.Lib;

    [Activity(
        Theme = "@style/Maui.SplashTheme",
        LaunchMode = LaunchMode.SingleTop,
        ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density,
        Exported = true)]
    [IntentFilter(
        new[] { Intent.ActionSend },
        Categories = new[] { Intent.CategoryDefault },
        DataMimeType = "text/plain")]
    public class ShareActivity : MauiAppCompatActivity
    {
        protected override async void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Handle the incoming share intent
            if (Intent.ActionSend.Equals(this.Intent?.Action) && this.Intent.Type?.StartsWith("text/") == true)
            {
                string? sharedText = this.Intent.GetStringExtra(Intent.ExtraText);

                if (!string.IsNullOrEmpty(sharedText))
                {
                    // Process the shared text/URL
                    await this.HandleSharedText(sharedText);
                }
            }
            else
            {
                this.Finish();
            }
        }

        private async Task HandleSharedText(string sharedText)
        {
            LinkProcessorOptions options = LinkProcessorOptions.LoadFromPreferences();

            using (LinkProcessor linkProcessor = new LinkProcessor(options))
            {
                Uri newUrl = await linkProcessor.Process(sharedText).ConfigureAwait(true);
                string launderedLink = newUrl.ToString();

                if (options.CopyToClipboard)
                {
                    await Clipboard.Default.SetTextAsync(launderedLink).ConfigureAwait(true);
                }

                if (options.ShowShareDialog)
                {
                    await Share.Default.RequestAsync(new ShareTextRequest
                    {
                        Text = launderedLink,
                    }).ConfigureAwait(true);
                }

                this.Finish();
            }
        }
    }
}
