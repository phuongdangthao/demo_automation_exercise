---
name: test-planning-and-design
description: Turn approved project requirements into scoped test strategy, plans, risk assessments, scenarios, and traceability. Use for the project's planning or requirement-analysis phases; do not use to change product requirements.
---

# Test Planning and Design

Follow `qc-testing-lifecycle` for phase prerequisites, self-review, and QC handoffs. Read `docs/testing/testing-operating-model.md`, `requirements/automationexercise/requirements.md`, and the applicable planning templates before preparing deliverables.

## Planning

- Use only approved requirements, designs, constraints, and scope. Distinguish facts from assumptions and open questions; ask QC about missing or conflicting inputs instead of inventing behavior.
- Prepare the Test Strategy, Test Plan, and risk assessment using the supplied templates in `templates/test-planning/`. Preserve the template's structure and mark unsupported sections for clarification.
- State scope and exclusions, levels and types of testing, dependencies, environments, responsibilities, entry and exit criteria, and risks where supported by approved inputs.
- Keep API and non-functional testing out of scope unless an approved requirement or plan includes them.

## Requirement analysis and test design

- Use approved User Stories and Acceptance Criteria from the agreed source. Do not author or edit those source records.
- For every in-scope Acceptance Criterion, identify at least one suitable scenario or document why it is excluded.
- Consider positive, negative, boundary, and relevant exception paths. Make preconditions, steps, and expected results observable and specific.
- Assign stable scenario identifiers and map each scenario to its source User Story and Acceptance Criteria. Record unclear, conflicting, or non-testable criteria as requirement gaps with an owner or requested disposition.
- Check for duplicate scenarios, missing coverage, and unsupported assumptions before QC submission.

## Deliverables

Produce the artifacts required for the current phase: Test Strategy, Test Plan, risk assessment, module analysis, checklist, scenarios, traceability matrix, or requirement gap report. Include source versions and an AI self-review report. Submit to the designated QC gate; do not self-approve.

## Upstream inspiration

Adapted from the `test-strategy`, `test-planning`, and `risk-based-testing` concepts in [`petrkindlmann/qa-skills`](https://github.com/petrkindlmann/qa-skills/tree/b3bb61bd268b147476252c6ed5a0440c87b97441), reviewed 2026-12-14 at commit `b3bb61bd268b147476252c6ed5a0440c87b97441`. This skill is rewritten for the local QC gates, requirements, templates, and scope; upstream files are not copied.
