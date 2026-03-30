namespace TestLayer.Tests
{
    public class UC1_AccountCreationTests : BaseTest
    {
        [Theory]
        [InlineData(BrowserType.Chrome)]
        [InlineData(BrowserType.Firefox)]
        public void AccountCreation_WithValidData_ShouldLoginUser(BrowserType browserType)
        {
            TestLogger.Logger.Information(
                "UC1: Starting account creation test on {Browser}", browserType);

            InitBrowser(browserType);

            var loginName = TestDataGenerator.GenerateUniqueLoginName();
            var email = TestDataGenerator.GenerateUniqueEmail();

            TestLogger.Logger.Debug(
                "Generated credentials — login: {LoginName}, email: {Email}",
                loginName, email);

            // Step 1: Open the Home page
            var homePage = new HomePage();
            homePage.Open();
            TestLogger.Logger.Information("Opened Home page");

            // Step 2: Click "Login or register" in the header
            homePage.ClickLoginOrRegister();
            TestLogger.Logger.Information("Clicked Login or register link");

            // Step 3: Click Continue on "I am a new customer" section
            var loginPage = new LoginPage();
            loginPage.ClickNewCustomerContinue();
            TestLogger.Logger.Information("Clicked New Customer Continue button");

            // Step 4: Fill in all required fields on the registration form
            var registrationPage = new RegistrationPage();
            registrationPage.FillFirstName(TestDataGenerator.FirstName);
            registrationPage.FillLastName(TestDataGenerator.LastName);
            registrationPage.FillEmail(email);
            registrationPage.FillTelephone(TestDataGenerator.Telephone);
            registrationPage.FillAddress1(TestDataGenerator.Address1);
            registrationPage.FillCity(TestDataGenerator.City);
            registrationPage.SelectCountry(TestDataGenerator.CountryValue);
            registrationPage.SelectRegion(TestDataGenerator.RegionValue);
            registrationPage.FillPostcode(TestDataGenerator.Postcode);
            registrationPage.FillLoginName(loginName);
            registrationPage.FillPassword(TestDataGenerator.Password);
            registrationPage.FillConfirmPassword(TestDataGenerator.Password);
            registrationPage.AgreeToPrivacyPolicy();
            TestLogger.Logger.Information("Registration form filled");

            // Step 5: Submit the form
            registrationPage.ClickContinue();
            TestLogger.Logger.Information("Registration form submitted");

            // Step 6: Verify the account created confirmation page is shown
            var successPage = new AccountSuccessPage();

            successPage.IsSuccessPageDisplayed()
                .Should().BeTrue(
                    because: "after successful registration the confirmation page must appear");

            // Step 7: Verify the header already shows "Welcome back <username>"
            // The user is logged in immediately after registration on this page.
            successPage.IsLoggedInAs(TestDataGenerator.FirstName)
                .Should().BeTrue(
                    because: $"header must show 'Welcome back {TestDataGenerator.FirstName}' " +
                             $"immediately after registration");

            TestLogger.Logger.Information(
                "Welcome back header verified for user '{FirstName}'",
                TestDataGenerator.FirstName);

            // Step 8: Navigate to My Account page
            successPage.ClickContinue();
            TestLogger.Logger.Information("Clicked Continue on confirmation page");

            // Step 9: Verify My Account page is displayed with correct username
            var accountPage = new AccountPage();

            accountPage.GetPageHeading()
                .Should().ContainEquivalentOf("My Account",
                    because: "after clicking Continue the My Account page must be displayed");

            accountPage.GetPageUsername()
                .Should().Be(TestDataGenerator.FirstName,
                    because: "the page subtext must display the registered user's first name");

            TestLogger.Logger.Information(
                "UC1: Test passed on {Browser} — user '{LoginName}' created and verified",
                browserType, loginName);
        }
    }
}