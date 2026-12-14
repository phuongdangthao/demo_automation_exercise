---
name: dotnet-test-review-evidence
description: Run, review, and report this repository's NUnit UI test executions with traceable results and evidence. Use for authorized .NET test runs, failure classification, evidence assessment, or QC execution reports.
---

# .NET Test Review and Evidence

Follow `qc-testing-lifecycle` for Phase 04 and Phase 05 prerequisites, self-review, and approval gates. Read the project `README.md` and `docs/testing/testing-operating-model.md` before executing or reporting results.

## Execution

- Confirm the approved test scope, target environment, build or revision, and test-data readiness. Use only synthetic or explicitly approved data.
- Run the approved suite in each required browser separately: `APP_BROWSER=chrome` and `APP_BROWSER=edge`, using the configured 1920 × 1080 viewport. Keep the result files separate, following the repository's documented commands and naming.
- Do not infer a pass from a command exit alone if the requested evidence or result artifact is missing. Record tests that were skipped, blocked, or not run accurately.
- Capture or link the relevant NUnit/TRX result, logs, screenshots, and Playwright trace for failures or defined checkpoints. Record timestamp, browser, environment/build, test or scenario ID, and evidence location.

## Review and classification

- Check that each result corresponds to an approved scenario and that expected and actual behavior are both recorded.
- Classify failures as potential product issue, automation/script issue, test-data issue, or environment issue. Base the classification on observed evidence and leave uncertain causes unresolved rather than presenting them as facts.
- Report only `Passed`, `Failed`, `Blocked`, or `Not Run` according to the operating model. Never mark a test passed without evidence that actual behavior met the approved expected result.
- Before QC submission, reconcile totals against raw result files, verify evidence links, and include a self-review with checks, findings, limitations, and unresolved items.
- Submit execution results and defect drafts to the User Story owning QC. Do not create an Azure DevOps defect until that QC approves the draft. Final quality assessment and sign-off belong to the QC Leader.

## Upstream inspiration

Adapted from the `dotnet-test-runner`, `test-review`, and `test-evidence` skills in [`dotnet/skills` — dotnet-test plugin](https://github.com/dotnet/skills/tree/44d8f59da2402fd6e204ece65f460defd8bca8fa/plugins/dotnet-test), reviewed 2026-12-14 at commit `44d8f59da2402fd6e204ece65f460defd8bca8fa`. This skill narrows those workflows to the repository's NUnit UI suite, browser matrix, evidence expectations, and QC controls; upstream files are not copied.
