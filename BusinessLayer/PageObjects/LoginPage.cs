namespace BusinessLayer.PageObjects
{
    // Represents the Login/Register page reached after clicking
    // "Login or register" from the home page header.
    public class LoginPage : BasePage
    {
        private const string NewCustomerContinueButtonSelector =
            ".col-sm-6.newcustomer button[title='Continue']";

        public void ClickNewCustomerContinue() =>
            Click(NewCustomerContinueButtonSelector);
    }
}