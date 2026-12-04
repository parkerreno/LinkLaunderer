namespace LinkLaunderer.Test
{
    using LinkLaunderer.Lib;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    /// Provides unit tests for the default values of <see cref="LinkProcessorOptions"/>.
    /// </summary>
    [TestClass]
    public sealed class LinkProcessorOptionsTests
    {
        /// <summary>
        /// Verifies that the share dialog is shown by default and that automatic clipboard copying is off by default.
        /// </summary>
        [TestMethod]
        public void DefaultOptions_ShareOutputs_HaveExpectedDefaults()
        {
            LinkProcessorOptions options = LinkProcessorOptions.DefaultOptions();

            Assert.IsTrue(options.ShowShareDialog, "Share dialog should be shown by default.");
            Assert.IsFalse(options.CopyToClipboard, "Clipboard copying should be off by default.");
        }

        /// <summary>
        /// Verifies that the deshort YouTube links option is disabled by default.
        /// </summary>
        [TestMethod]
        public void DefaultOptions_DeshortYoutubeLinks_IsDisabled()
        {
            LinkProcessorOptions options = LinkProcessorOptions.DefaultOptions();

            Assert.IsFalse(options.DeshortYoutubeLinks, "DeshortYoutubeLinks should default to false.");
        }

        /// <summary>
        /// Verifies the default domain replacements map X and Twitter to nitter.space and no longer replace TikTok.
        /// </summary>
        [TestMethod]
        public void DefaultOptions_DomainReplacements_HaveExpectedDefaults()
        {
            LinkProcessorOptions options = LinkProcessorOptions.DefaultOptions();

            Assert.AreEqual("nitter.space", options.DomainReplacements["x.com"], "x.com should be replaced with nitter.space.");
            Assert.AreEqual("nitter.space", options.DomainReplacements["twitter.com"], "twitter.com should be replaced with nitter.space.");
            Assert.IsFalse(options.DomainReplacements.ContainsKey("tiktok.com"), "The dead sticktock.com replacement should be removed.");
        }
    }
}
