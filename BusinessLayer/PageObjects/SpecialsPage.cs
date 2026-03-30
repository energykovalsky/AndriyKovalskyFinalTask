using OpenQA.Selenium;

namespace BusinessLayer.PageObjects
{
    public class SpecialsPage : BasePage
    {
        private const string SpecialsMenuLinkSelector = "li[data-id='menu_specials'] a";
        private const string LimitSelectSelector      = "#limit";
        private const string ProductTilesSelector     = ".thumbnails.grid .col-md-3";
        private const string PriceNewSelector         = ".pricenew";
        private const string PriceOldSelector         = ".priceold";

        public void OpenViaHeader() => Click(SpecialsMenuLinkSelector);

        public void SetProductsPerPage(string value)
        {
            SelectByValue(LimitSelectSelector, value);
            // Selecting a value triggers JS page reload — wait for tiles to reappear.
            _wait.Until(d =>
                d.FindElements(By.CssSelector(ProductTilesSelector)).Count > 0);
        }

        public IReadOnlyCollection<IWebElement> GetAllProductTiles() =>
            FindElements(ProductTilesSelector);

        // A product has a discount when its original price is greater than its current price.
        public bool ProductHasDiscount(IWebElement productTile)
        {
            var newPriceElements = productTile.FindElements(By.CssSelector(PriceNewSelector));
            var oldPriceElements = productTile.FindElements(By.CssSelector(PriceOldSelector));

            if (newPriceElements.Count == 0 || oldPriceElements.Count == 0)
                return false;

            var newPrice = ParsePrice(newPriceElements[0].Text);
            var oldPrice = ParsePrice(oldPriceElements[0].Text);

            return oldPrice > newPrice;
        }

        private static decimal ParsePrice(string text) =>
            decimal.Parse(
                text.Replace("$", "").Trim(),
                System.Globalization.CultureInfo.InvariantCulture);
    }
}