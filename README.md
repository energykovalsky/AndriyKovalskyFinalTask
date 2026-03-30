# AutomationTestStore — Selenium WebDriver Test Automation
Automated Testing in .NET Fundamentals Course
by Andriy Kovalskyi

# Task Description

Automated test suite for [automationteststore.com](https://automationteststore.com).

---
## Scenarios
- UC-1: New account creation and post-registration login verification
- UC-2: Login name field validation — boundary value and equivalence partition tests
- UC-3: All products on the Special Offers page must have a discount

---
## Prerequisites
- .NET 10.0 SDK
- Google Chrome (latest stable)
- Mozilla Firefox 121+
- Visual Studio 2022 / 2026

---
## Solution Structure
```
AutomationTestStoreFinalTask.sln
│
├── BusinessLayer/                      UI layer — Page Object Model
│   └── PageObjects/
│       ├── BasePage.cs                	Shared driver, explicit wait, helper methods
│       ├── LoginPage.cs               	Login/Register page
│       ├── RegistrationPage.cs        	Account registration form
│       ├── AccountSuccessPage.cs      	Post-registration confirmation page
│       ├── AccountPage.cs             	My Account dashboard
│       └── SpecialsPage.cs            	Special Offers page
├── CoreLayer/                         	Infrastructure layer
│   ├── BrowserType.cs                  Enum: Chrome, Firefox
│   ├── Configuration.cs               	Reads appsettings.json
│   ├── appsettings.json               	BaseUrl and default browser setting
│   └── WebDriver/
│       ├── DriverFactory.cs           	Factory Method — creates IWebDriver per browser
│       └── WebDriverWrapper/
│           └── Browser.cs             	Singleton — one driver instance per thread
└── TestLayer/                         	Test layer — xUnit
    ├── GlobalUsings.cs                	Global using directives
    ├── xunit.runner.json              	Parallel execution configuration
    ├── Base/
    │   └── BaseTest.cs               	Browser init and IDisposable teardown
    ├── Logging/
    │   └── TestLogger.cs             	Serilog setup — console + rolling file
    ├── TestData/
    │   └── TestDataGenerator.cs      	Runtime-generated unique user data
    └── Tests/
        ├── UC1_AccountCreationTests.cs
        ├── UC2_LoginNameValidationTests.cs
        └── UC3_SpecialOffersTests.cs
```

---

## Configuration
`CoreLayer/appsettings.json`:
```json
{
  "Browser": "Chrome",
  "BaseUrl": "https://automationteststore.com"
}
```

Supported `Browser` values: `Chrome`, `Firefox`

---

## How to Run
```bash
# Run all tests
dotnet test

# Run with detailed console output
dotnet test --logger "console;verbosity=detailed"

# Run a specific use case
dotnet test --filter "ClassName=UC1_AccountCreationTests"
dotnet test --filter "ClassName=UC2_LoginNameValidationTests"
dotnet test --filter "ClassName=UC3_SpecialOffersTests"
```

---
## Test Coverage
| UC 	| Test Method 							                    | Browsers 		    | Tests |
|-------|-----------------------------------------------------------|-------------------|-------|
| UC-1 	| `AccountCreation_WithValidData_ShouldLoginUser` 		    | Chrome, Firefox 	| 2 	|
| UC-2 	| `LoginName_WhenInvalid_ShouldShowValidationError` 		| Chrome, Firefox 	| 10 	|
| UC-2 	| `LoginName_WhenValid_ShouldNotShowValidationError` 		| Chrome, Firefox 	| 2 	|
| UC-3 	| `SpecialOffers_WhenOpened_AllProductsShouldHaveDiscount` 	| Chrome, Firefox 	| 2 	|

Tests run in **parallel** across 4 threads (`xunit.runner.json`).
Each thread gets its own isolated browser via `ThreadLocal<Browser>`.

---
## Logs

Written after each run to:
```
TestLayer/bin/Debug/net10.0/logs/test-run-YYYYMMDD.log
```

---
## Design Patterns
| Pattern 		        | File 			    | Description 							                        |
|-----------------------|-------------------|---------------------------------------------------------------|
| **Singleton** 	    | `Browser.cs` 		| One `IWebDriver` per thread — safe for parallel execution 	|
| **Factory Method** 	| `DriverFactory.cs`| Creates Chrome or Firefox driver from `BrowserType` enum 	    |
