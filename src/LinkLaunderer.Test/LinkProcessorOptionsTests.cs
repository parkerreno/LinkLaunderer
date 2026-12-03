namespace LinkLaunderer.Test
{
    using LinkLaunderer.Lib;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    /// Provides unit tests for the share output options on <see cref="LinkProcessorOptions"/>.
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
    }
}
