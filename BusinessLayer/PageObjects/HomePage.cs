using CoreLayer;
using CoreLayer.WebDriver.WebDriverWrapper;

namespace BusinessLayer.PageObjects
{
    public class HomePage : BasePage
    {
        // Selector targets the "Login or register" link in the top navigation bar.
        // This link is only present when no user is logged in.
        private const string LoginOrRegisterLinkSelector =
            "ul#customer_menu_top a[href*='account/login']";

        public void Open() =>
            Browser.Instance.NavigateTo(Configuration.BaseUrl);

        public void ClickLoginOrRegister() =>
            Click(LoginOrRegisterLinkSelector);
    }
}