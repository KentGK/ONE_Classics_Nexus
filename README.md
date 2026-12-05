Here's the improved `README.md` file incorporating the new content while maintaining the existing structure and coherence:

# Project Title

## Overview

This project is designed to provide a comprehensive solution for managing appraisals within a WinForms application. The following sections detail the architecture, components, and workflows of the Appraisal module.

## Local database

The API's default local connections target the MariaDB database `one_classics_nexus_test` on `localhost:3306`. Swagger requests use this database, so changes made through the API affect the test database. Configure credentials locally and use the standard ASP.NET Core configuration overrides (such as `ConnectionStrings__DefaultConnection` and `ConnectionStrings__MariaDb`) when a different connection is needed; environment variables take precedence over `appsettings.json`. If `MariaDb` is not configured, its connection factory uses `DefaultConnection`.

### Client contacts

Contact persistence matches the live `one_classics_nexus_test.client_contacts` schema: `display_name`, `first_name`, `last_name`, `title`, `department`, communication fields, lifecycle flags, `row_version`, and user-audit fields. No database migration is required. Older SQL exports and design baselines using `contact_name` / `contact_role` are not the runtime contract; inspect `SHOW CREATE TABLE client_contacts` before applying schema changes.

Contact JSON uses `displayName` and `title`, not the nonexistent `contactType`, `jobTitle`, `contactName`, or `contactRole` fields. POST and PUT require `firstName` and `lastName` (up to 100 characters each), `email` (254), and `phone` (40). Optional fields are `displayName` (200, defaults to the full name), `title` (120), `department` (100), `alternatePhone` (40), `preferredContactMethod` (`EMAIL`, `PHONE`, `SMS`, `MAIL`, `OTHER`), `notes`, and `isPrimary`. PUT also accepts `isActive` and requires the `rowVersion` returned by GET. Stale updates return 409; a primary contact must be active. Contact ownership is not editable.

For example, POST `/api/clients/{clientId}/contacts` with `{"firstName":"Ada","lastName":"Lovelace","title":"Owner","email":"ada@example.com","phone":"555-0100","isPrimary":false}`. Writes require an authenticated user ID for audit fields, following the existing client-write policy; absent identity returns 401 rather than writing a placeholder actor. POST generates the contact ID, timestamps, initial version and actor fields. GET and successful PUT return the stored fields, including lifecycle, version and audit information. Contact pickers continue to exclude inactive contacts. Request snapshots have no separate contact role or address because the live contact table has neither.

## Appraisal Module Map (`ONE_Classics_Nexus.WinForms`)

This section documents the Appraisal module as it is currently hosted in the active WinForms shell architecture.

### 1) Active Shell Architecture

**Application entry point:** `ONE_Classics_Nexus.WinForms/Program.cs`

The WinForms application now starts from `MainShellForm`, which is the primary shell for navigation and module hosting.

**Shell responsibilities:**

- Global navigation
- Shell header and context text
- Dashboard and queue presentation
- Child form hosting in the main content area
- Top-level status messaging

**Shell form:** `ONE_Classics_Nexus.WinForms/Forms/Shell/MainShellForm.cs`

**Primary shell regions:**

- Left navigation rail
- Top header
- Dashboard/content region
- Child module host (`contentPanel`)
- Shell status messaging via `SetStatus(...)`

---

### 2) Appraisal Module Load Path

The Appraisal module is opened through shell navigation rather than directly from the legacy `MainForm`.

**Current route:**

1. User selects `Appraisals` in `MainShellForm`
2. `NavButton_Click(...)` handles the selection
3. Shell resolves the module through `IFormFactory`
4. Shell loads `AppraisalWorkspaceForm` into `contentPanel`

**Current implementation path:**

- `MainShellForm` ? `NavButton_Click(...)`
- `LoadChildForm(_formFactory.CreateForm<AppraisalWorkspaceForm>())`

This means the Appraisal workspace is a child form hosted inside the shell rather than a standalone dialog launched from the deprecated `MainForm`.

---

### 3) Appraisal Domain Entity Components

**File:** `ONE_Classics_Nexus.Domain/Entities/Appraisal.cs`

**Canonical appraisal fields:**

- **Identity and relationships**
  - `AppraisalId`
  - `VehicleId`
  - `AppraisalNumber`
  - `AppraisalRequestId`
  - `ClientId`
  - `AssignedAppraiserId`
  - `AssignedReviewerId`
- **Workflow and status**
  - `AppraisalType`
  - `Status`
  - `IntakeStatus`
  - `InspectionStatus`
  - `ValuationStatus`
  - `ReportStatus`
- **Date/concurrency**
  - `EffectiveDateUtc`
  - `CreatedAtUtc`
  - `UpdatedAtUtc`
  - `RowVersion`

**Domain behaviors:**

- `Create(...)`
- `SetStatus(...)`
- `AssignAppraiser(...)`
- `AssignReviewer(...)`
- `SetEffectiveDate(...)`
- `Touch()`

---

### 4) Appraisal Workspace Composition

**Workspace form:** `ONE_Classics_Nexus.WinForms/Forms/Appraisals/AppraisalWorkspaceForm.cs`

**Primary controls:**

- `AppraisalHeaderControl`
  - Displays appraisal title, subject vehicle, status badge, and save/refresh actions
- `AppraisalSummaryControl`
  - Shows quick appraisal summary fields
- `AppraisalWorkflowControl`
  - Section navigation for workspace pages
- `contentHost`
  - Hosts the currently active appraisal page
- `StatusStrip`
  - Shows local workspace status, row version, and API status

**Workspace sections (`AppraisalWorkspaceSection`):**

1. `Overview`
2. `Intake`
3. `Vehicle`
4. `Inspection`
5. `Comparables`
6. `Valuation`
7. `Review`
8. `Report`

---

### 5) Page Responsibilities

Each workspace page inherits `WorkspacePageBase` and implements `IAppraisalWorkspacePage`.

- `AppraisalOverviewPage`
  - High-level lifecycle snapshot of appraisal state
- `AppraisalIntakePage`
  - Canonical editable appraisal fields
  - Captures `UpdateAppraisalWorkspaceRequest`
  - Drives dirty-state tracking
- `AppraisalVehiclePage`
  - Subject vehicle summary and module navigation action
- `AppraisalInspectionPage`
  - Inspection summary and actions (`Open`, `Start`)
- `AppraisalComparablesPage`
  - Comparable count and navigation action
- `AppraisalValuationPage`
  - Valuation summary and actions (`Open`, `Run`)
- `AppraisalReviewPage`
  - Readiness checklist derived from currently loaded context
- `AppraisalReportPage`
  - Report summary and actions (`Open`, `Generate`)

---

### 6) Appraisal Workspace State and Service Flow

**State and orchestration**

- `AppraisalWorkspaceViewModel`
- `AppraisalWorkspaceState`

**Service layer**

- `IAppraisalWorkspaceService`
- `AppraisalWorkspaceService`

**Models**

- `AppraisalWorkspaceDto`
- `UpdateAppraisalWorkspaceRequest`

**Flow summary:**

1. Shell hosts `AppraisalWorkspaceForm`
2. Workspace uses `AppraisalWorkspaceViewModel`
3. ViewModel calls `IAppraisalWorkspaceService`
4. Service reads/writes appraisal workspace data from the API
5. `RowVersion` is used for optimistic concurrency on save
6. Workspace rebinds server-owned timestamps and version values after successful updates

---

### 7) Legacy Note

`MainForm` is deprecated and should not be treated as the authoritative navigation source for the Appraisal module.

Any architecture, workflow, or README documentation should reference:

- `MainShellForm` for shell/module hosting
- `AppraisalWorkspaceForm` for the appraisal workspace UI

---

### 8) Known Gaps

The current shell-based Appraisal wiring has two known gaps:

1. **No appraisal context is passed into the workspace on shell load**
   - `MainShellForm` creates `AppraisalWorkspaceForm` as a child form, but does not call `LoadAppraisalAsync(appraisalId)`.
   - As a result, the workspace can open without a bound appraisal record unless loading is triggered elsewhere.

2. **Shell status text does not reflect actual module behavior**
   - The `Appraisals` navigation route loads a real `AppraisalWorkspaceForm`, but the shell still sets status to `Appraisals - Coming Soon`.
   - This status message is inconsistent with the actual routed module behavior.

These gaps should be resolved before treating shell-based appraisal navigation as fully integrated.

---

## Contributing

We welcome contributions to improve the project. Please follow the standard guidelines for contributing, including forking the repository and submitting pull requests.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Acknowledgments

We would like to thank all contributors and the community for their support and feedback.

This revised README maintains the original structure while enhancing clarity and coherence, ensuring that all relevant information is presented in a logical flow.