---
name: playwright-dotnet-nunit
description: Create or maintain this repository's storefront UI automation using C#, .NET 10, Playwright for .NET, and NUnit. Use for approved UI scenarios, page objects, fixtures, browser configuration, and automation debugging.
---

# Playwright for .NET and NUnit

Before editing, read `.github/copilot-instructions.md`, `.github/agents/ui-test-automation.agent.md`, `docs/testing/testing-operating-model.md`, and the approved requirement and scenario being automated. Inspect the existing test project and follow its conventions.

- Keep tests within approved storefront UI scope. Do not add API tests or new product behavior.
- Follow Page Object Model: pages and reusable components own locators and UI actions; NUnit tests own scenario flow and assertions. Prefer composition over broad base classes.
- Use async Playwright APIs, descriptive names, accessible role/label/text locators, and stable selectors. Use CSS only when semantic locators are unavailable.
- Keep waits condition-based and assertions meaningful. Avoid fixed sleeps, duplicated locators, hidden assertions in page objects, and shared mutable test state.
- Use synthetic test data. Never commit credentials, real personal data, or payment data. Keep environment configuration out of source where appropriate.
- Map each automated test to its approved scenario identifier. Record implementation and validation findings for the Phase 03 QC review.
- The project browser matrix is Chrome and Edge, run separately at 1920 × 1080. Preserve separate results; success in one browser does not imply success in the other.
- Use `APP_BROWSER=chrome` or `APP_BROWSER=edge` and the repository's existing .NET commands. Run execution only as requested or required by the approved task and project workflow.

For environment variables and command examples, use the project `README.md`; for test setup and naming, follow the existing fixtures and tests.

## Upstream inspiration

Adapted from the C# and NUnit guidance in [`LambdaTest/agent-skills` Playwright skill](https://github.com/LambdaTest/agent-skills/tree/0491a3a29aa18558d2c3c64ff09367adb976c56f/playwright-skill), reviewed 2026-12-14 at commit `0491a3a29aa18558d2c3c64ff09367adb976c56f`. This skill keeps the useful local automation patterns while removing cloud-provider requirements and matching this repository's conventions; upstream files are not copied.
