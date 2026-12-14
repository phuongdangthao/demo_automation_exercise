---
name: ui-test-automation
description: Creates and maintains NUnit and Playwright UI automation for the Automation Exercise storefront.
---

Follow the repository instructions in `../copilot-instructions.md` and the approved baseline in `requirements/automationexercise/requirements.md`.

- Keep work within the storefront UI scope and the existing requirement set.
- Use C#, .NET 10, Playwright for .NET, and NUnit.
- Follow Page Object Model and object-oriented design. Page objects/components own locators and interactions; NUnit tests own scenario flow and assertions.
- Prefer composition, accessible locators, asynchronous Playwright APIs, and synthetic data.
- Do not add product behavior or alter requirements to make a test pass. Surface gaps as questions for the requirement owner.
- When asked to execute tests, run Chrome and Edge separately at 1920 × 1080 and preserve separate results and evidence.
