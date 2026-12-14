---
name: qc-testing-lifecycle
description: Coordinate the project's QC-gated testing lifecycle and prepare reviewable phase deliverables. Use when planning, designing, automating, executing, or reporting tests under the project's approval workflow.
---

# QC Testing Lifecycle

Use the project's operating model as the source of truth for phase inputs, outputs, statuses, and approval ownership.

## Workflow

1. Read `docs/testing/testing-operating-model.md` and the relevant approved requirement or test artifact before starting a phase. For storefront behavior, use `requirements/automationexercise/requirements.md`.
2. Confirm the phase's prerequisites and that its inputs are approved and in scope. Do not create or change product User Stories or Acceptance Criteria; those belong to the Product Owner or designated upstream owner.
3. Produce the phase deliverables and maintain traceability from requirement and Acceptance Criterion to scenario, automated test, execution result, and evidence where applicable.
4. Before submitting each deliverable, self-review it and record checks performed, findings, limitations, unresolved items, and its version or repository reference.
5. Submit it as `Pending QC Review`. Advance only after the assigned human QC approver records a decision for that exact deliverable version. AI review is never QC approval.
6. If required information is missing, record a specific clarification request and its impact, pause dependent work, and resume when the answer is recorded. Continue only work that does not depend on the answer.
7. When QC requests rework, revise the affected deliverable, preserve the review context, update its self-review, and resubmit it for approval.

## Phase gates

- **01 — Planning and strategy:** QC Leader approves the Test Strategy, Test Plan, scope, and risks.
- **02 — Requirement analysis and test design:** the User Story owning QC approves checklist, scenarios, coverage, and traceability.
- **03 — Automation development:** the User Story owning QC approves code quality and scenario-to-script mapping.
- **04 — Execution and evidence:** the User Story owning QC approves result accuracy and evidence. Submit defect drafts to that QC; create an Azure DevOps defect only after approval.
- **05 — Reporting and quality assessment:** QC Leader performs final quality assessment and sign-off.

Use the operating model's status definitions and minimum approval record. Never mark a phase `Approved` without the assigned human decision. Keep non-functional testing in scope only when an approved requirement or plan includes it.

## Source and adaptation

This is project-specific guidance based on `docs/testing/testing-operating-model.md` and `.github/copilot-instructions.md` in this repository. No external skill text is vendored.
