# WTW ICT Playwright Automation Project

## Overview

This project is a data driven **C# Playwright-based BDD Automation Framework** built for testing the WTW ICT website.

## Tech Stack

- .NET9 for runtime
- Playwright for browser automation
- Reqnroll (Successor of SpecFlow) for BDD
- Nunit as the testrunner
- Extent Reports for reporting 
- Page Object Model as the design pattern
- Google Chrome is used as default browser

## Framework Structure
```
Wtw.Ict.PlaywrightTests/
 - Features/                       # BDD feature files
 - StepDefinitions/                # Step implementations
 - Pages/                          # Page Object classes  
 - Hooks/                          # Test setup/teardown  
 - Wtw.Ict.PlaywrightTests.csproj  # .csproject

```

## How to Setup and Execute Tests

### Prerequsite
 1. Check if .NET9 is already installed
 ``` dotnet --version```
 
 2. If not, download and install .NET9 SDK from https://dotnet.microsoft.com/en-us/download/dotnet/9.0
 3. Ensure Google Chrome is installed on your machine.
 
### Setup Instructions
1. Clone the repository ```git clone <repo_url>```

    1.1 Open the solution in an editor(eg: VS code )

    1.2 Navigate to project folder to perform rest of the steps ```cd <project_folder>```
2. Restore NuGet packages ```dotnet restore```
3. Clean and Build the solution ``` dotnet clean``` and ```dotnet build```
4. Execute the Test ``` dotnet test``` 
    
     (optional)Execute Test with BDD tag ```dotnet test --filter "TestCategory=ictSearch"```


5. After execution, test results can be found in: ```<Project Folder>\TestResults```



## Notes
-  Tests are configured to run in Google Chrome browser on your machine. Hence```Channel = "chrome"``` is explicitly set in ```Hooks/Hooks.cs``` during Playwright initialization.

- (Optional) If you want to run tests using Playwright’s bundled browser (Chromium) instead of your system Chrome, remove ```Channel = "chrome"``` and run:

```dotnet tool restore``` then
```dotnet playwright install```

- - (`dotnet tool restore` installs Playwright CLI tools defined in `.config/dotnet-tools.json`, and `dotnet playwright install` downloads the Chromium browser binaries.)