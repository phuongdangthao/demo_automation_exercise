# Automation Exercise UI Test Project

Starter UI automation project for the [Automation Exercise storefront](https://automationexercise.com/). The approved sample behavior is documented in [`requirements/automationexercise/requirements.md`](requirements/automationexercise/requirements.md), and the QC workflow is in [`docs/testing/testing-operating-model.md`](docs/testing/testing-operating-model.md).

## Stack and design

- .NET 10, C#, Playwright for .NET, and NUnit.
- Page Object Model: pages and reusable components encapsulate UI locators and interactions.
- Tests own the scenario flow and assertions. Shared UI components are composed into page objects.
- Desktop storefront UI scope only. API testing is out of scope.
- Browser runs use a 1920 × 1080 viewport and select Chrome or Edge with `APP_BROWSER`.

## Repository layout

```text
.
├── .github/
│   ├── agents/                 # Copilot role instructions
│   └── copilot-instructions.md # Shared implementation rules
├── docs/testing/               # Testing workflow and planning docs
├── requirements/               # Sample product requirements
├── templates/test-planning/    # Planning templates
└── tests/AutomationExercise.UiTests/
    ├── Components/             # Reusable UI components
    ├── Configuration/          # Browser and environment configuration
    ├── Fixtures/               # NUnit and browser lifecycle
    ├── Pages/                  # Page objects
    ├── TestData/               # Synthetic test data guidance
    └── Tests/                  # NUnit scenarios
```

## Prerequisites

- .NET 10 SDK.
- Google Chrome and Microsoft Edge installed locally.
- Network access to `https://automationexercise.com/`.

## Restore and run

Restore dependencies and build the solution:

```sh
dotnet restore AutomationExercise.sln
dotnet build AutomationExercise.sln
```

Run the smoke test separately in each browser. The default browser is Chrome and headless mode is enabled.

```sh
APP_BROWSER=chrome dotnet test AutomationExercise.sln --logger "trx;LogFileName=chrome.trx"
APP_BROWSER=edge dotnet test AutomationExercise.sln --logger "trx;LogFileName=edge.trx"
```

On PowerShell, set the environment variable with `$env:APP_BROWSER = "chrome"` or `$env:APP_BROWSER = "edge"` before running `dotnet test`.

Optional settings:

| Variable | Default | Values |
|---|---|---|
| `APP_BROWSER` | `chrome` | `chrome`, `edge` |
| `APP_HEADLESS` | `true` | `true`, `false` |
| `APP_BASE_URL` | `https://automationexercise.com` | Storefront base URL |

The selected browser maps to Playwright's installed Chrome (`chrome`) or Edge (`msedge`) channel. Install the selected browser on the machine before running. Each browser run should be reviewed independently.
