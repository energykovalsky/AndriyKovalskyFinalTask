namespace BusinessLayer.PageObjects
{
    public class AccountSuccessPage : BasePage
    {
        private const string SuccessHeadingSelector = "h1.heading1 .maintext";
        private const string ContinueButtonSelector = "a.btn-default[title='Continue']";
        private const string WelcomeTextSelector    = "#customer_menu_top .menu_text";

        // Uses GetText() which goes through Wait.Until — reliable for both browsers.
        // The site applies CSS text-transform: uppercase, so comparison is case-insensitive.
        public bool IsSuccessPageDisplayed()
        {
            try
            {
                // Wait for the heading element to appear, then compare case-insensitively.
                FindElement(SuccessHeadingSelector);
                var text = GetText(SuccessHeadingSelector);
                return text?.IndexOf("account has been created", StringComparison.OrdinalIgnoreCase) >= 0;
            }
            catch
            {
                return false;
            }
        }

        public string GetWelcomeText() => GetText(WelcomeTextSelector);

        public bool IsLoggedInAs(string firstName) =>
            GetWelcomeText().Contains(
                $"Welcome back {firstName}",
                StringComparison.OrdinalIgnoreCase);

        public void ClickContinue() => Click(ContinueButtonSelector);
    }
}