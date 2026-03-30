using OpenQA.Selenium;

namespace BusinessLayer.PageObjects
{
    public class RegistrationPage : BasePage
    {
        private const string FirstNameSelector          = "#AccountFrm_firstname";
        private const string LastNameSelector           = "#AccountFrm_lastname";
        private const string EmailSelector              = "#AccountFrm_email";
        private const string TelephoneSelector          = "#AccountFrm_telephone";
        private const string Address1Selector           = "#AccountFrm_address_1";
        private const string CitySelector               = "#AccountFrm_city";
        private const string ZoneDropdownSelector       = "#AccountFrm_zone_id";
        private const string PostcodeSelector           = "#AccountFrm_postcode";
        private const string CountryDropdownSelector    = "#AccountFrm_country_id";
        private const string LoginNameSelector          = "#AccountFrm_loginname";
        private const string PasswordSelector           = "#AccountFrm_password";
        private const string ConfirmPasswordSelector    = "#AccountFrm_confirm";
        private const string PrivacyCheckboxSelector    = "#AccountFrm_agree";
        private const string ContinueButtonSelector     = "#AccountFrm button[type='submit']";

        // :has() is a CSS4 pseudo-class supported in Chrome 105+ and Firefox 121+.
        // The task says we need to use only CSS locators
        // It is the only clean CSS-ONLY way to reach the .help-block sibling
        // from the input's ancestor .form-group without using XPath.
        private const string LoginNameErrorSelector =
            ".form-group:has(#AccountFrm_loginname) .help-block";

        private const string AlertErrorSelector = ".alert-danger";

        public void FillFirstName(string value)       => TypeText(FirstNameSelector, value);
        public void FillLastName(string value)        => TypeText(LastNameSelector, value);
        public void FillEmail(string value)           => TypeText(EmailSelector, value);
        public void FillTelephone(string value)       => TypeText(TelephoneSelector, value);
        public void FillAddress1(string value)        => TypeText(Address1Selector, value);
        public void FillCity(string value)            => TypeText(CitySelector, value);
        public void FillPostcode(string value)        => TypeText(PostcodeSelector, value);
        public void FillLoginName(string value)       => TypeText(LoginNameSelector, value);
        public void FillPassword(string value)        => TypeText(PasswordSelector, value);
        public void FillConfirmPassword(string value) => TypeText(ConfirmPasswordSelector, value);

        public void SelectCountry(string value)       => SelectByValue(CountryDropdownSelector, value);

        public void SelectRegion(string value)
        {
            // Wait for the target option to appear before attempting to select it.
            _wait.Until(d =>
                d.FindElements(By.CssSelector($"#AccountFrm_zone_id option[value='{value}']"))
                 .Count > 0);
            SelectByValue(ZoneDropdownSelector, value);
        }

        public void AgreeToPrivacyPolicy()
        {
            var checkbox = FindElement(PrivacyCheckboxSelector);
            if (!checkbox.Selected)
                checkbox.Click();
        }

        public void ClickContinue() => Click(ContinueButtonSelector);

        public bool IsLoginNameErrorDisplayed()
        {
            if (!IsElementVisible(LoginNameErrorSelector))
                return false;
            return !string.IsNullOrWhiteSpace(GetText(LoginNameErrorSelector));
        }

        public string GetLoginNameErrorText()   => GetText(LoginNameErrorSelector);
        public bool IsAlertErrorDisplayed()     => IsElementVisible(AlertErrorSelector);
        public string GetAlertErrorText()       => GetText(AlertErrorSelector);
    }
}