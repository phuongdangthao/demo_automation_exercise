# AI-Assisted Testing Lifecycle | Operating Model

A QC-governed operating model using GitHub Copilot Agent, Azure DevOps and Playwright with C#

|**DOCUMENT PURPOSE**|**CORE PRINCIPLE**|
| :- | :- |
|Define an end-to-end workflow for AI-assisted test planning, test design, automation development, execution and reporting.|AI performs the work and prepares evidence. QC reviews and approves each gate. AI must not approve its own deliverables.|

# **Executive summary**
This proposal establishes a controlled testing lifecycle in which GitHub Copilot Agents support the Testing team across five phases. Each phase has defined inputs, AI activities, outputs and a mandatory Quality Control (QC) approval gate. The model aims to improve speed and consistency while preserving human accountability, traceability and auditability.

Recommended operating principle: AI performs the testing activities; QC controls the quality gates.
# **1. Objectives and design principles**
- Standardize how AI is used throughout the testing lifecycle.
- Use approved requirements and artifacts as controlled inputs to downstream phases.
- Maintain traceability from approved project requirements and User Stories in the agreed work-item source to test scenarios, automation scripts, execution results and evidence.
- Work from User Stories and Acceptance Criteria approved by their upstream owner; the AI Agent does not create or modify product User Stories or decide product scope.
- Require an explicit QC decision before the workflow advances from one phase to the next.
- Keep human accountability for quality decisions, risk acceptance and final testing sign-off.
- Make AI outputs reviewable, versioned and reproducible wherever practical.
# **2. End-to-end workflow**
### Clarification requests

- When the AI Agent needs information to proceed, it asks QC a specific question and records the question, affected work and impact.
- Pause the affected work while waiting. If QC's response is delayed, keep the request and conversation open until QC responds; do not abandon the question or proceed by assumption. Unaffected work may continue when it does not depend on the missing information.
- The AI Agent records QC's response and uses it to resume the affected work.

### Work item ownership and testing scope

- Product Owners or designated upstream owners create and maintain User Stories and Acceptance Criteria in the agreed work-item source.
- The Testing Team and AI Agent consume approved, in-scope User Stories and Acceptance Criteria. They do not create or modify product User Stories or Acceptance Criteria.
- Testing covers only approved, in-scope requirements. Non-functional testing is included only when it is explicitly in scope; record exclusions and raise unclear scope with QC.

### Scope changes

- The Product Owner (PO) updates the User Story or relevant requirement before work proceeds against the changed scope.
- The QC who owns the User Story assesses the impact and triggers the earliest affected phase.
- The AI Agent resumes from that phase and updates affected deliverables. The assigned QC re-reviews them and records approval for each current version before the workflow advances.

### AI self-review before QC review

- Before every QC submission, the AI Agent reviews the deliverable and provides a review report covering checks performed, findings, limitations and unresolved items.
- **Round 1** means the initial AI-generated draft. The AI Agent includes its review report with the Round 1 submission and updates the report with each resubmission.
- The report supports QC's independent review and does not replace QC assessment or approval.

## **Phase 01 — Test Planning & Strategy**
- Analyze project documents; prepare Test Strategy, Test Plan and risk assessment.

**Gate 01: The QC Leader approves the Test Strategy, Test Plan, scope and risks.**

## **Phase 02 — Requirement Analysis & Test Design**
- Analyze approved, in-scope User Stories and Acceptance Criteria from the agreed source; create the Test Checklist, Test Scenarios and traceability.

**Gate 02: The QC who owns the User Story approves the Test Checklist, Test Scenarios, coverage and traceability.**

## **Phase 03 — Test Automation Development**
- Implement Playwright + C# scripts, reusable components and test data; build and validate.

**Gate 03: The QC who owns the User Story approves code quality and scenario-to-script mapping.**

## **Phase 04 — Test Execution & Evidence**
- Execute approved scripts; capture results, screenshots, logs and traces; analyze failures.

**Gate 04: The QC who owns the User Story approves execution accuracy and evidence. Defect drafts also require approval from that QC before the Agent creates them in Azure DevOps.**

## **Phase 05 — Test Reporting & Quality Assessment**
- Consolidate coverage, results, defects and risks into the final report.

**Gate 05: The QC Leader performs the final quality assessment and sign-off.**
# **3. Detailed phase definitions**
## **Phase 01 — Test Planning & Strategy**
**Inputs**

- Business Requirement Document (BRD), Software Requirement Specification (SRS), technical design and architecture documents.
- Project scope, constraints, dependencies and non-functional requirements.
- The Test Strategy template provided by QC as a DOCX file.
- The Test Plan template provided by QC as a DOCX file.

**AI Agent activities**

1. Read and analyze the supplied project documents.
1. Identify application modules, key functionality and testing considerations.
1. Define testing scope (in scope / out of scope), test levels and test types.
1. Identify risks, assumptions, dependencies and mitigation options.
1. Prepare the Test Strategy by completing the provided DOCX template and following its sections and structure; flag any section that cannot be completed from available information.
1. Prepare the Test Plan by completing the provided DOCX template and following its sections and structure; flag any section that cannot be completed from available information.
1. Run completeness and consistency checks and list unresolved questions.

**Expected outputs**

|**Deliverable**|**Contents**|
| :- | :- |
|Test Strategy|Completed QC-provided DOCX template covering the overall testing approach, levels, types, tools, standards and quality principles.|
|Test Plan|Completed QC-provided DOCX template covering scope, resources, schedule, environments, responsibilities, entry/exit criteria and dependencies.|
|Risk Assessment|Testing risks, impact, likelihood and proposed mitigations.|
|Requirement / Module Analysis|Identified modules, functionality and relevant requirement sources.|

**Gate 01 — QC Leader approval criteria**

- Scope and exclusions are accurate and agreed.
- Appropriate testing levels and types are covered.
- Risks, dependencies, assumptions and constraints are visible.
- The plan is feasible and aligned with project objectives.
- Open questions are clearly identified rather than silently assumed.
## **Phase 02 — Requirement Analysis & Test Design**
**Inputs**

- Approved Test Strategy and Test Plan.
- Approved User Stories, descriptions, Acceptance Criteria and linked requirements supplied in the agreed work-item source (for example, Azure DevOps).
- Relevant designs, API specifications and dependency information.

**AI Agent activities**

1. Retrieve the approved User Stories and related work items from the agreed source; confirm they are in scope and do not create or modify the source User Stories or Acceptance Criteria.
1. Analyze each User Story and its Acceptance Criteria.
1. Identify positive, negative, boundary and exception scenarios.
1. Flag missing, ambiguous, conflicting or non-testable Acceptance Criteria.
1. Create a high-level Test Checklist and detailed Test Scenarios.
1. Map each scenario to its User Story and Acceptance Criteria.
1. Check for duplicate scenarios, coverage gaps and unclear expected results.

**Expected outputs**

|**Deliverable**|**Contents**|
| :- | :- |
|Test Checklist|High-level verification points organized by feature or requirement.|
|Test Scenarios|Scenario ID, linked requirement, preconditions, steps and expected results.|
|Requirement Traceability Matrix|Mapping between User Stories, Acceptance Criteria and Test Scenarios.|
|Requirement Gap Report|Missing, ambiguous, conflicting or non-testable requirements.|

**Gate 02 — User Story owning QC approval criteria**

- Every Acceptance Criterion has appropriate test coverage or a documented rationale for exclusion.
- Positive, negative, boundary and relevant edge cases are considered.
- Preconditions, steps and expected results are clear and testable.
- Traceability to the source User Story and Acceptance Criteria is maintained.
- Requirement gaps and assumptions are visible and have an owner or disposition.
## **Phase 03 — Test Automation Development**
**Inputs**

- QC-approved Test Scenarios.
- Existing automation framework, repository structure and coding standards.
- Environment configuration, test data requirements and secrets-handling rules.

**AI Agent activities**

1. Inspect the existing framework before creating or changing code.
1. Identify reusable page objects, actions, fixtures, helpers and conventions.
1. Design the automation approach and map each automated test to its Test Scenario ID.
1. Implement Playwright automation using C# and the agreed test framework (for example, NUnit).
1. Implement reliable locators, assertions, waits, setup and teardown.
1. Prepare or reference test data and configuration safely.
1. Run formatting, build, compile and appropriate smoke validation.
1. Review the code for maintainability, duplication, reliability and security concerns.

**Expected outputs**

|**Deliverable**|**Contents**|
| :- | :- |
|Automation Scripts|Playwright + C# test code implementing approved scenarios.|
|Reusable Components|Page objects, actions, fixtures, helpers and assertions.|
|Test Data / Configuration|Documented data requirements and safe environment configuration.|
|Automation Mapping|Test Scenario ID mapped to automated test name or ID.|
|Code Review / Validation Report|Build and validation results, identified issues and limitations.|

**Gate 03 — User Story owning QC approval criteria**

- The implementation matches the approved scenario and expected result.
- Locators and assertions are reliable and meaningful.
- Reusable components follow the agreed framework and coding standards.
- Test data, configuration and secrets are handled safely.
- The solution builds and passes the required initial validation.
- The mapping between scenarios and automated tests is complete.
## **Phase 04 — Test Execution & Evidence Collection**
**Inputs**

- QC-approved automation scripts and Test Scenarios.
- Available test environment, test accounts and approved test data.
- Execution configuration and environment readiness criteria.

**AI Agent activities**

1. Check environment readiness and record relevant environment/build information.
1. Execute the approved test suite using the agreed configuration.
1. Capture execution logs and screenshots at defined checkpoints and on failures.
1. Collect Playwright traces and other diagnostics where appropriate.
1. Compare actual results with expected results and assign execution statuses.
1. Analyze failures and distinguish potential product defects from script, data or environment issues.
1. Prepare defect drafts with reproduction steps, impact and supporting evidence, linked to the relevant User Story.
1. Submit each defect draft to the QC who owns that User Story for approval; create the defect in Azure DevOps only after that QC approves it.

**Expected outputs**

|**Deliverable**|**Contents**|
| :- | :- |
|Execution Report|Test ID, status, expected result, actual result, timestamp and environment/build.|
|Screenshots|Visual evidence linked to the relevant test and step.|
|Execution Logs|Diagnostic logs and error details.|
|Playwright Traces|Browser actions and diagnostic information for investigation.|
|Defect / Bug Drafts|Potential issue, linked User Story, reproduction steps, impact and supporting evidence. Submit to the User Story owning QC for approval; create in Azure DevOps only after approval.|
|Result Mapping|Test Scenario ID linked to its execution result and evidence locations.|

Recommended execution statuses

|**Status**|**Definition**|
| :- | :- |
|Passed|Actual result meets the approved expected result.|
|Failed|Actual result does not meet the approved expected result, with sufficient evidence.|
|Blocked|Execution cannot proceed because of an identified blocker.|
|Not Run|The test was not executed in this cycle.|

**Gate 04 — User Story owning QC approval criteria**

- Execution scope and completeness are clear, including tests not run.
- Results accurately reflect observed behavior.
- Failures have relevant logs, screenshots or traces where applicable.
- Potential product defects are distinguished from automation, data and environment failures.
- Each defect draft is reviewed by the QC who owns its User Story before the Agent creates it in Azure DevOps.
- Evidence is accessible, correctly linked and sufficient for review.
## **Phase 05 — Test Reporting & Quality Assessment**
**Inputs**

- QC-reviewed execution results and evidence.
- Defect information and outstanding issue status.
- Approved Test Plan, Test Strategy, coverage information and exit criteria.

**AI Agent activities**

- Consolidate execution results across the approved scope.
- Calculate execution statistics and requirement/scenario coverage using defined denominators.
- Summarize passed, failed, blocked and not-run tests.
- Summarize defects by severity, status and affected functionality.
- Identify residual risks, exclusions and outstanding dependencies.
- Assess results against the approved exit criteria.
- Generate the final Test Execution Report and clearly identify any limitations.

**Expected outputs**

- Test Execution Summary and coverage report.
- Defect summary and outstanding issue list.
- Evidence index or repository links.
- Outstanding risks, exclusions and exit-criteria assessment.
- Final Test Execution Report.

**Gate 05 — QC Leader final sign-off**

- Testing scope and execution completeness are accurately represented.
- Coverage and statistics are traceable to source data.
- Critical defects and unresolved issues are visible.
- Exit criteria are assessed and exceptions are documented.
- Evidence supports the report conclusions.
- Any residual risk is accepted by the authorized stakeholder.

Possible final decisions

|**Decision**|**Meaning**|
| :- | :- |
|Approved|Testing is complete and the agreed exit criteria are satisfied.|
|Rejected|Additional testing, correction or evidence is required.|
|Conditionally Approved|Testing is accepted with documented outstanding risks or exceptions approved by the authorized stakeholder.|

# **4. Roles and responsibilities**

|**Role**|**Primary responsibility**|**Owner**|
| :- | :- | :- |
|Director|Defines testing direction, scope, standards, priorities and acceptance criteria for deliverables.|QC Leader|
|Product Owner / Requirement Owner|Creates and maintains product User Stories and Acceptance Criteria and approves requirement-scope changes.|Product Owner or designated upstream owner|
|Performer|Analyzes requirements, creates artifacts, implements automation, executes tests and prepares reports.|GitHub Copilot Agents|
|Assessor|Independently reviews assigned deliverables, checks evidence and records the approval decision.|QC Leader or User Story owning QC, according to the approval matrix below|
|Tools / Systems|Provide work-item access, source control, development, execution and evidence storage.|Azure DevOps, GitHub, VS Code, .NET and Playwright|

### QC approval ownership

|**Phase / deliverable**|**Approver**|
| :- | :- |
|Phase 01: Test Strategy, Test Plan and Risk Assessment|QC Leader|
|Phase 02: Test Checklist, Test Scenarios and traceability|QC who owns the User Story|
|Phase 03: Automation scripts, components and scenario mapping|QC who owns the User Story|
|Phase 04: Execution results and evidence|QC who owns the User Story|
|Defect / Bug draft, before creation in Azure DevOps|QC who owns the linked User Story|
|Phase 05: Final Test Execution Report and sign-off|QC Leader|

Important control: an AI Agent may perform self-checks and report its own validation results, but it must not act as the QC approver or approve its own deliverables.
# **5. Proposed Copilot Agent structure**
Use a main Testing Orchestrator Agent to coordinate specialized Agents. Start with clear responsibilities and handoff contracts; the orchestrator should only unlock a downstream phase after it can verify an explicit QC approval record.

|**Agent**|**Responsibility**|**Typical handoff**|
| :- | :- | :- |
|Testing Orchestrator|Coordinates phases, checks prerequisites, tracks status and routes work for review.|Phase status, approved artifact references and next action.|
|Test Planning Agent|Analyzes project documents and drafts strategy, plan and risk assessment.|Draft strategy, plan, assumptions and open questions.|
|Test Design Agent|Analyzes approved, in-scope User Stories from the agreed source and creates testing artifacts.|Test Checklist, Test Scenarios, coverage mapping and requirement gaps.|
|Automation Agent|Implements and validates Playwright + C# automation.|Code changes, test mapping and build/validation results.|
|Execution Agent|Runs approved tests and collects evidence and failure diagnostics.|Execution results, evidence index and defect drafts submitted to the User Story owning QC.|
|Reporting Agent|Consolidates results, coverage, defects and risks into a report.|Final report and exit-criteria assessment.|

These are logical responsibilities. They can be implemented as separate GitHub Copilot custom agents, with documented handoffs and shared project instructions.
# **6. QC approval gate and workflow status model**

|**Status**|**Meaning**|**Allowed next action**|
| :- | :- | :- |
|Not Started|Phase has not begun.|Start phase when prerequisites are met.|
|In Progress|AI is working on the phase.|Complete work and run self-checks.|
|Pending QC Review|AI has submitted a deliverable and its self-review report to the assigned approver.|Wait for that QC decision; do not advance.|
|Rework Required|QC rejected the deliverable and supplied feedback.|Revise and resubmit for review.|
|Waiting for QC Clarification|AI has asked QC for information needed to proceed with affected work; the request and conversation remain open.|Keep affected work paused until QC responds; record the clarification and then resume.|
|Approved|QC approved the deliverable/version.|Unlock the next phase if all prerequisites are met.|
|Completed|Phase is closed and its approved outputs are recorded.|Retain artifacts and audit information.|

## **Minimum approval record**
- Phase and gate identifier.
- Deliverable name, version and repository or file reference.
- QC approver identity, role and decision.
- Approval or rejection date/time.
- Review comments and required changes.
- AI Agent identity/version and relevant run reference.
- Links to validation results and supporting evidence.
- AI Agent's self-review report for the submitted draft; include an updated report with each resubmission and record checks performed, findings, limitations and unresolved items.
- For a defect, the linked User Story, owning QC approver, approval decision and date/time before the Azure DevOps defect is created.

Control rule: a phase can be marked Approved only by its assigned human QC approver. A rejected phase returns to Rework Required. The orchestrator must verify the approval record for the exact artifact version before allowing the next phase to start. After the PO updates a User Story or relevant requirement, the User Story owning QC identifies and triggers the earliest affected phase; affected downstream deliverables must be updated and approved at their gates before progression.
# **7. Recommended technical architecture**

|**Area**|**Recommended option**|**Notes**|
| :- | :- | :- |
|AI Agent|GitHub Copilot Agent Mode / custom agents|Use specialized roles and explicit handoff instructions.|
|Agent instructions|.github/agents/\*.agent.md|Define each agent's role, allowed tools, inputs and outputs.|
|Project-wide instructions|.github/copilot-instructions.md|Store shared standards, framework conventions and safety rules.|
|Reusable prompts|.github/prompts/\*.prompt.md|Store repeatable task prompts for the team.|
|Automation|Playwright + C#|Use the existing framework and agreed patterns.|
|Test framework|NUnit (or team-approved framework)|Standardize setup, assertions, fixtures and reporting.|
|Build / validation|.NET CLI|Build, test and smoke validation.|
|Requirements|Azure DevOps Boards and REST API / suitable MCP integration|Use authorized access to read and update work items.|
|Source control|GitHub|Version scripts, instructions and reviewable artifacts.|
|Evidence|Screenshots, logs, Playwright traces|Store with stable links and test identifiers.|
|Reporting|Markdown / HTML / JSON|Keep machine-readable results alongside a human-readable report.|

Azure DevOps integration note: Copilot does not automatically gain access to an ADO organization simply because Agent Mode is enabled. Configure an authorized integration such as Azure DevOps REST APIs or a suitable MCP server, with least-privilege permissions and secure credential handling.

For an Azure DevOps Free setup without Azure Test Plans, an initial implementation can store test scenarios and reports as Markdown/JSON in the repository or as appropriately structured work items. This avoids making Azure Test Plans a prerequisite for the pilot.
# **8. Implementation roadmap**
**Step 1 — Foundation:** Define workflow, agent roles, project instructions, templates, coding standards, approval rules and evidence conventions.

**Step 2 — Planning Agent:** Pilot document analysis and generation of Test Strategy, Test Plan and risk assessment.

**Step 3 — Test Design Agent:** Integrate with Azure DevOps and generate checklist, scenarios and traceability.

**Step 4 — Automation Agent:** Generate and validate Playwright + C# scripts against the existing framework.

**Step 5 — Execution Agent:** Execute approved scripts and collect structured results and evidence.

**Step 6 — Reporting Agent:** Generate consolidated execution, coverage, defect and risk reports.

**Step 7 — Orchestration and controls:** Connect phase handoffs and enforce human QC approvals before progression.
# **9. Success measures for the pilot**

|**Measure**|**What to evaluate**|
| :- | :- |
|Requirement traceability|Percentage of in-scope Acceptance Criteria mapped to approved scenarios.|
|Scenario quality|QC acceptance rate, rework rate and number of requirement gaps found.|
|Automation quality|Build success, scenario-to-script mapping, maintainability and flaky-test rate.|
|Execution reliability|Repeatability of results and correct classification of product vs. test/environment failures.|
|Evidence completeness|Percentage of required results with accessible, correctly linked evidence.|
|QC efficiency|Review time per phase and number of review cycles.|
|Reporting accuracy|Consistency between raw execution data and final report statistics.|

Set baseline values during the pilot before defining numeric targets. Do not optimize only for the number of scripts generated; measure correctness, maintainability, evidence quality and QC effort.
# **10. Key governance and safety controls**
- Human approval is mandatory at all five gates; AI self-review is not a substitute.
- Use least-privilege access for Azure DevOps and GitHub; do not place tokens, passwords or secrets in prompts or committed files.
- Do not execute destructive tests or modify shared environments without explicit authorization and safeguards.
- Keep test data synthetic or approved for the target environment; protect personal and confidential data.
- Record source requirement versions, code revisions, environment/build details and execution timestamps.
- Do not report a test as Passed unless the observed result and required evidence support that status.
- Create an Azure DevOps defect only after the QC who owns its linked User Story approves the defect draft. Do not close defects automatically unless the team has explicitly approved that workflow and its safeguards.
- Preserve rejected versions and QC feedback where auditability requires them.
# **11. Recommended first deliverable**
Before building all Agents, create a Testing AI Operating Model package containing: (1) the five-phase workflow, (2) input/output templates for each phase, (3) QC gate checklists, (4) status and approval-record definitions, (5) shared Copilot instructions and (6) a pilot based on an upstream-approved User Story with representative test scenarios.

Recommended starting point: implement the Foundation and Planning Agent first. Validate the quality of the generated Test Strategy and Test Plan with QC, then proceed phase by phase.
# **Document control**

|**Field**|**Value**|
| :- | :- |
|Document|AI-Assisted Testing Lifecycle — QC-Governed Operating Model|
|Audience|Senior QC Engineers, QC Leads and Testing Team|
|Status|Proposed|
|Technology focus|GitHub Copilot Agent, Azure DevOps, Playwright + C#|
|Approval model|Human QC approval required at Gates 01–05|

AI-assisted testing | QC-governed workflow
