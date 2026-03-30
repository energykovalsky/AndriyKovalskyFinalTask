namespace TestLayer.Tests
{
    public class UC3_SpecialOffersTests : BaseTest
    {
        [Theory]
        [InlineData(BrowserType.Chrome)]
        [InlineData(BrowserType.Firefox)]
        public void SpecialOffers_WhenOpened_AllProductsShouldHaveDiscount(
            BrowserType browserType)
        {
            TestLogger.Logger.Information(
                "UC3: Starting Special Offers test on {Browser}", browserType);

            InitBrowser(browserType);

            // Step 1: Open the Home page
            var homePage = new HomePage();
            homePage.Open();
            TestLogger.Logger.Information("Opened Home page");

            // Step 2: Click "Specials" in the header navigation
            var specialsPage = new SpecialsPage();
            specialsPage.OpenViaHeader();
            TestLogger.Logger.Information("Navigated to Special Offers page via header");

            // Step 3: Set items per page to 50 to ensure all products are visible at once
            specialsPage.SetProductsPerPage("50");
            TestLogger.Logger.Information("Set products per page to 50");

            // Step 4: Collect all product tiles on the page
            var productTiles = specialsPage.GetAllProductTiles();

            productTiles.Should().NotBeEmpty(
                because: "the Special Offers page must display at least one product");

            TestLogger.Logger.Information(
                "Found {Count} products on Special Offers page", productTiles.Count);

            // Step 5: Verify every product has a discount (original price > current price)
            foreach (var tile in productTiles)
            {
                specialsPage.ProductHasDiscount(tile)
                    .Should().BeTrue(
                        because: "every product on the Special Offers page must have a discount");
            }

            TestLogger.Logger.Information(
                "UC3: All {Count} products verified with discount on {Browser}",
                productTiles.Count, browserType);
        }
    }
}