namespace LinkLaunderer.Test
{
    using LinkLaunderer.Lib;
    using Microsoft.VisualStudio.TestTools.UnitTesting;

    /// <summary>
    /// Provides unit tests for the LinkProcessor class to verify correct processing of various social media URLs.
    /// </summary>
    /// <remarks>
    /// Unfortunately these tests require internet access - in the future, I'd like to emulate/mock all or some of the http calls.
    /// </remarks>
    [TestClass]
    public sealed class LinkProcessorTests
    {
        /// <summary>
        /// Verifies that a full TikTok URL with query parameters is processed correctly without host replacement.
        /// </summary>
        [TestMethod]
        public async Task TikTok_FullWithQueryParams_NoReplacement()
        {
            string url = "https://www.tiktok.com/@shophikikomori/video/7550414052816604429?_r=1&_t=ZT-90sHupOVCc1";
            LinkProcessor processor = new LinkLaunderer.Lib.LinkProcessor(TestHelpers.DefaultLinkProcessorOptionsWithoutReplacements);
            Uri result = await processor.Process(url);

            Assert.IsNotNull(result);
            Assert.AreEqual("www.tiktok.com", result.Host, "Host should remain unchanged");
            Assert.AreEqual("https://www.tiktok.com/@shophikikomori/video/7550414052816604429", result.ToString(), "Output url does not match expected value");
        }

        /// <summary>
        /// Verifies that a TikTok short link is expanded to the full URL without host replacement.
        /// </summary>
        [TestMethod]
        public async Task TikTok_ShortLink_NoReplacement()
        {
            string url = "https://www.tiktok.com/t/ZP8DFHpxu/";
            LinkProcessor processor = new LinkLaunderer.Lib.LinkProcessor(TestHelpers.DefaultLinkProcessorOptionsWithoutReplacements);
            Uri result = await processor.Process(url);

            Assert.IsNotNull(result);
            Assert.AreEqual("www.tiktok.com", result.Host, "Host should remain unchanged");
            Assert.AreEqual("https://www.tiktok.com/@/video/7558813645413600525", result.ToString(), "Output url does not match expected value");
        }

        /// <summary>
        /// The TikTok home page redirects to a relative link, rather than an absolute link, so this test ensures that
        /// edge case is handled correctly.
        /// </summary>
        [TestMethod]
        public async Task TikTok_HomePage_NoReplacement()
        {
            string url = "https://www.tiktok.com/";
            LinkProcessor processor = new LinkLaunderer.Lib.LinkProcessor(TestHelpers.DefaultLinkProcessorOptionsWithoutReplacements);
            Uri result = await processor.Process(url);

            Assert.IsNotNull(result);
            Assert.AreEqual("www.tiktok.com", result.Host, "Host should remain unchanged");
            Assert.AreEqual("https://www.tiktok.com/", result.ToString(), "Output url does not match expected value");
        }

        /// <summary>
        /// Verifies that a full TikTok URL with query parameters is processed correctly with host replacement to sticktock.com.
        /// </summary>
        [TestMethod]
        public async Task TikTok_FullWithQueryParams_WithReplacement()
        {
            string url = "https://www.tiktok.com/@shophikikomori/video/7550414052816604429?_r=1&_t=ZT-90sHupOVCc1";
            LinkProcessorOptions options = LinkProcessorOptions.DefaultOptions();
            options.DomainReplacements["tiktok.com"] = "sticktock.com";
            LinkProcessor processor = new LinkLaunderer.Lib.LinkProcessor(options);
            Uri result = await processor.Process(url);

            Assert.IsNotNull(result);
            Assert.AreEqual("sticktock.com", result.Host, "Host should remain unchanged");
            Assert.AreEqual("https://sticktock.com/@shophikikomori/video/7550414052816604429", result.ToString(), "Output url does not match expected value");
        }

        /// <summary>
        /// Verifies that a TikTok short link is expanded and host is replaced with sticktock.com.
        /// </summary>
        [TestMethod]
        public async Task TikTok_ShortLink_WithReplacement()
        {
            string url = "https://www.tiktok.com/t/ZP8DFHpxu/";
            LinkProcessorOptions options = LinkProcessorOptions.DefaultOptions();
            options.DomainReplacements["tiktok.com"] = "sticktock.com";
            LinkProcessor processor = new LinkLaunderer.Lib.LinkProcessor(options);
            Uri result = await processor.Process(url);

            Assert.IsNotNull(result);
            Assert.AreEqual("sticktock.com", result.Host, "Host should remain unchanged");
            Assert.AreEqual("https://sticktock.com/@/video/7558813645413600525", result.ToString(), "Output url does not match expected value");
        }

        /// <summary>
        /// Verifies that X and Twitter links are replaced with the nitter.space host while preserving the path.
        /// </summary>
        /// <param name="url">The X or Twitter URL to process.</param>
        [TestMethod]
        [DataRow("https://x.com/MishaalRahman/status/2115135649875669489")]
        [DataRow("https://twitter.com/MishaalRahman/status/2115135649875669489")]
        public async Task XAndTwitter_DefaultOptions_ReplacedWithNitterSpace(string url)
        {
            LinkProcessor processor = new LinkLaunderer.Lib.LinkProcessor();
            Uri result = await processor.Process(url);

            Assert.IsNotNull(result);
            Assert.AreEqual("nitter.space", result.Host, "Host should be replaced with nitter.space");
            Assert.AreEqual("https://nitter.space/MishaalRahman/status/2115135649875669489", result.ToString(), "Output url does not match expected value");
        }

        /// <summary>
        /// Verifies that a full YouTube URL without query parameters is processed correctly without modification.
        /// </summary>
        [TestMethod]
        public async Task Youtube_FullLinkNoParams()
        {
            string url = "https://www.youtube.com/watch?v=kN8zXuhOsPA";
            LinkProcessor processor = new LinkLaunderer.Lib.LinkProcessor();
            Uri result = await processor.Process(url);

            Assert.IsNotNull(result);
            Assert.AreEqual("www.youtube.com", result.Host, "Host should remain unchanged");
            Assert.AreEqual(url, result.ToString(), "Output url should match input");
        }

        /// <summary>
        /// Verifies that a full YouTube URL with query parameters has the extra parameters removed.
        /// </summary>
        [TestMethod]
        public async Task Youtube_FullLinkWithParams()
        {
            string url = "https://www.youtube.com/watch?v=5wxF7pAQqdc&feature=youtu.be";
            LinkProcessor processor = new LinkLaunderer.Lib.LinkProcessor();
            Uri result = await processor.Process(url);

            Assert.IsNotNull(result);
            Assert.AreEqual("www.youtube.com", result.Host, "Host should remain unchanged");
            Assert.AreEqual("https://www.youtube.com/watch?v=5wxF7pAQqdc", result.ToString(), "Output url does not match expected value.");
        }

        /// <summary>
        /// Verifies that a YouTube short link (youtu.be) without parameters is expanded to the full youtube.com URL.
        /// </summary>
        [TestMethod]
        public async Task Youtube_ShortLinkNoParams()
        {
            string url = "https://youtu.be/9E1dytfmFxA";
            LinkProcessor processor = new LinkLaunderer.Lib.LinkProcessor();
            Uri result = await processor.Process(url);

            Assert.IsNotNull(result);
            Assert.AreEqual("www.youtube.com", result.Host, "Host should be youtube.com (redirected location).");
            Assert.AreEqual("https://www.youtube.com/watch?v=9E1dytfmFxA", result.ToString(), "Output url does not match expected value");
        }

        /// <summary>
        /// Verifies that a YouTube short link (youtu.be) with parameters is expanded to the full youtube.com URL with parameters removed.
        /// </summary>
        [TestMethod]
        public async Task Youtube_ShortLinkWithParams()
        {
            string url = "https://youtu.be/5wxF7pAQqdc?si=wmWFr92_Qz02J6q8";
            LinkProcessor processor = new LinkLaunderer.Lib.LinkProcessor();
            Uri result = await processor.Process(url);

            Assert.IsNotNull(result);
            Assert.AreEqual("www.youtube.com", result.Host, "Host should be youtube.com (redirected location).");
            Assert.AreEqual("https://www.youtube.com/watch?v=5wxF7pAQqdc", result.ToString(), "Output url does not match expected value");
        }

        /// <summary>
        /// Verifies that a YouTube Shorts link is laundered to a standard watch link when the deshort option is enabled.
        /// </summary>
        [TestMethod]
        [DataRow("https://www.youtube.com/shorts/NXohXsPsfhA")]
        [DataRow("https://www.youtube.com/shorts/NXohXsPsfhA/")]
        [DataRow("https://www.youtube.com/shorts/NXohXsPsfhA?feature=share")]
        public async Task Youtube_ShortsLink_DeshortEnabled(string url)
        {
            LinkProcessorOptions options = LinkProcessorOptions.DefaultOptions();
            options.DeshortYoutubeLinks = true;
            LinkProcessor processor = new LinkProcessor(options);
            Uri result = await processor.Process(url);

            Assert.IsNotNull(result);
            Assert.AreEqual("www.youtube.com", result.Host, "Host should remain unchanged");
            Assert.AreEqual("https://www.youtube.com/watch?v=NXohXsPsfhA", result.ToString(), "Output url does not match expected value");
        }

        /// <summary>
        /// Verifies that a standard YouTube watch link is not modified by the deshort option.
        /// </summary>
        [TestMethod]
        public async Task Youtube_FullLink_DeshortEnabled()
        {
            string url = "https://www.youtube.com/watch?v=kN8zXuhOsPA";
            LinkProcessorOptions options = LinkProcessorOptions.DefaultOptions();
            options.DeshortYoutubeLinks = true;
            LinkProcessor processor = new LinkProcessor(options);
            Uri result = await processor.Process(url);

            Assert.IsNotNull(result);
            Assert.AreEqual("www.youtube.com", result.Host, "Host should remain unchanged");
            Assert.AreEqual(url, result.ToString(), "Output url should match input");
        }
    }
}
