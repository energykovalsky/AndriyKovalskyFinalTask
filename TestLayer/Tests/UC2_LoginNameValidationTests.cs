namespace TestLayer.Tests
{
    public class UC2_LoginNameValidationTests : BaseTest
    {
        private const string ExpectedErrorMessage =
            "Login name must be alphanumeric only and between 5 and 64 characters!";

        [Theory]
        [InlineData(BrowserType.Chrome, "")]               // BVA: empty — below min
        [InlineData(BrowserType.Chrome, "abcd")]           // BVA: 4 chars — one under min (5)
        [InlineData(BrowserType.Chrome, "user@123")]       // EP: non-alphanumeric character @
        [InlineData(BrowserType.Chrome, "user name")]      // EP: non-alphanumeric character space
        [InlineData(BrowserType.Chrome, "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")] // BVA: 65 chars — one over max (64)
        [InlineData(BrowserType.Firefox, "")]
        [InlineData(BrowserType.Firefox, "abcd")]
        [InlineData(BrowserType.Firefox, "user@123")]
        [InlineData(BrowserType.Firefox, "user name")]
        [InlineData(BrowserType.Firefox, "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa")]
        public void LoginName_WhenInvalid_ShouldShowValidationError(
            BrowserType browserType, string loginName)
        {
            TestLogger.Logger.Information(
                "UC2: Testing invalid login name '{LoginName}' on {Browser}",
                loginName, browserType);

            InitBrowser(browserType);

            // Step 1: Open the Home page
            var homePage = new HomePage();
            homePage.Open();

            // Step 2: Click "Login or register" in the header
            homePage.ClickLoginOrRegister();

            // Step 3: Click Continue on "I am a new customer" section
            var loginPage = new LoginPage();
            loginPage.ClickNewCustomerContinue();

            // Step 4: Enter the invalid login name — leave all other fields blank
            var registrationPage = new RegistrationPage();
            if (!string.IsNullOrEmpty(loginName))
                registrationPage.FillLoginName(loginName);

            // Step 5: Submit the form
            registrationPage.ClickContinue();
            TestLogger.Logger.Debug(
                "Submitted form with login name: '{LoginName}'", loginName);

            // Step 6: Verify the login name validation error is shown
            registrationPage.IsLoginNameErrorDisplayed()
                .Should().BeTrue(
                    because: $"login name '{loginName}' is outside the valid range");

            registrationPage.GetLoginNameErrorText()
                .Should().Be(ExpectedErrorMessage,
                    because: "the error message must exactly match the expected text");

            TestLogger.Logger.Information(
                "UC2: Validation error correctly shown for '{LoginName}' on {Browser}",
                loginName, browserType);
        }

        [Theory]
        [InlineData(BrowserType.Chrome)]
        [InlineData(BrowserType.Firefox)]
        public void LoginName_WhenValid_ShouldNotShowValidationError(BrowserType browserType)
        {
            // Login names are generated at runtime to avoid server-side "already taken" errors.
            // Hardcoded valid names fail after first run because they get registered permanently.
            var exactlyFiveChars = $"u{Random.Shared.Next(1000, 9999)}"; // BVA: exactly min (5)
            var midRangeLoginName = TestDataGenerator.GenerateUniqueLoginName(); // EP: valid range

            TestLogger.Logger.Information(
                "UC2: Testing valid login names on {Browser} — min: '{Min}', mid: '{Mid}'",
                browserType, exactlyFiveChars, midRangeLoginName);

            InitBrowser(browserType);

            // --- BVA: exactly 5 chars (minimum valid boundary) ---

            // Step 1: Open the Home page
            var homePage = new HomePage();
            homePage.Open();

            // Step 2: Click "Login or register" in the header
            homePage.ClickLoginOrRegister();

            // Step 3: Click Continue on "I am a new customer" section
            var loginPage = new LoginPage();
            loginPage.ClickNewCustomerContinue();

            var registrationPage = new RegistrationPage();
            registrationPage.FillLoginName(exactlyFiveChars);
            registrationPage.ClickContinue();

            registrationPage.IsLoginNameErrorDisplayed()
                .Should().BeFalse(
                    because: $"'{exactlyFiveChars}' has exactly 5 chars and is valid");

            TestLogger.Logger.Information(
                "UC2: Min boundary '{Login}' passed on {Browser}",
                exactlyFiveChars, browserType);

            // --- EP: mid-range valid name ---
            // Navigate back to home page for a clean second check
            homePage.Open();
            homePage.ClickLoginOrRegister();
            loginPage.ClickNewCustomerContinue();

            registrationPage.FillLoginName(midRangeLoginName);
            registrationPage.ClickContinue();

            registrationPage.IsLoginNameErrorDisplayed()
                .Should().BeFalse(
                    because: $"'{midRangeLoginName}' is valid alphanumeric within range");

            TestLogger.Logger.Information(
                "UC2: Mid-range '{Login}' passed on {Browser}",
                midRangeLoginName, browserType);
        }
    }
}