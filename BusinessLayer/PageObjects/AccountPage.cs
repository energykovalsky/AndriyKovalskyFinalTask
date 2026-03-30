namespace BusinessLayer.PageObjects
{
    public class AccountPage : BasePage
    {
        private const string WelcomeTextSelector    = "#customer_menu_top .menu_text";
        private const string PageHeadingSelector    = "h1.heading1 .maintext";
        private const string PageUsernameSelector   = "h1.heading1 .subtext";

        public string GetWelcomeText()    => GetText(WelcomeTextSelector);
        public string GetPageHeading()    => GetText(PageHeadingSelector);
        public string GetPageUsername()   => GetText(PageUsernameSelector);

        public bool IsLoggedInAs(string firstName) =>
            GetWelcomeText().Contains(
                $"Welcome back {firstName}",
                StringComparison.OrdinalIgnoreCase);
    }
}