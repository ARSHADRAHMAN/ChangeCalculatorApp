ChangeCalculatorApp
===================

Simple UK change calculator console app written in .NET 10.

Prerequisites
-------------
- .NET 10 SDK installed (dotnet CLI)
- Optional: GitHub Actions is included for CI in .github/workflows/dotnet-sonarqube.yml

Build
-----
From the repository root:

dotnet build

Run
---
Run the console app from the project folder or from the solution root:

dotnet run --project ChangeCalculatorApp/ChangeCalculatorApp.csproj

Usage
-----
- The app prompts for product price and amount paid.
- You can quit at either prompt by entering `q` or `exit`.
- If an invalid value is entered the app will re-prompt. After an error the app asks whether you want to try again (y/n). Entering `n` (or leaving blank) exits.

Tests
-----
This repository currently contains xUnit tests under ChangeCalculatorApp/Tests. To ensure reliable test discovery and CI you should put tests into a dedicated test project. Recommended steps to create a proper test project:

1. Create an xUnit test project:

   dotnet new xunit -o ChangeCalculatorApp.Tests

2. Add a project reference to the application project:

   dotnet add ChangeCalculatorApp.Tests/ChangeCalculatorApp.Tests.csproj reference ChangeCalculatorApp/ChangeCalculatorApp.csproj

3. Add the test project to the solution (optional):

   dotnet sln add ChangeCalculatorApp.Tests/ChangeCalculatorApp.Tests.csproj

4. Move or copy tests (ChangeCalculatorTest.cs) into the new test project and adjust namespace if necessary.

5. Run tests:

   dotnet test

CI (GitHub Actions)
-------------------
- A workflow is provided at .github/workflows/dotnet-sonarqube.yml (build + test). It runs on push and pull_request to main/master and uses .NET 10.

Notes and recommendations
-------------------------
- Keep the console UI small (Program.cs) and keep business logic in ChangeCalculatorService for testability.
- Consider moving tests into a dedicated test project for proper test discovery and CI.
- If you want code coverage or other CI features, I can add coverlet integration and upload coverage artifacts to the workflow.
