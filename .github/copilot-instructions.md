# Project instructions

## Scope and stack

- This repository is a UI automation project for the Automation Exercise storefront.
- Use C#, .NET 10, Playwright for .NET, and NUnit.
- Keep API testing out of scope unless the requirements are explicitly changed.
- Read `requirements/automationexercise/requirements.md` as the source of expected product behavior.

## Design

- Use Page Object Model: page objects and reusable components encapsulate locators and UI actions.
- Keep scenario flow and assertions in NUnit tests. Avoid assertions inside page objects.
- Prefer composition for shared UI such as headers and navigation. Avoid broad base classes and duplicated locators.
- Use descriptive names, small focused methods, nullable reference types, and async Playwright APIs.
- Selectors should prefer accessible roles, labels, and stable user-facing text. Use CSS selectors only when semantic locators are unavailable.

## Test data and execution

- Use synthetic data only. Never commit credentials, real personal details, or real payment details.
- Browser selection uses `APP_BROWSER=chrome` or `APP_BROWSER=edge`; runs use a 1920 × 1080 viewport.
- Keep browser outcomes in separate result files. Do not treat a pass in one browser as a pass in the other.
- Do not change requirements as part of test implementation. Record ambiguity for the requirement owner.
