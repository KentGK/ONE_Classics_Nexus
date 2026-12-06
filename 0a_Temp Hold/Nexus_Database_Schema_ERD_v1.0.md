# ONE Classics Nexus Database Schema (ERD + SQL) v1.0

## Purpose

This document defines the canonical database structure for the ONE Classics Nexus solution. It maps the API contract, DDS implementation design, and API ↔ DB ↔ Repository Mapping Matrix into a MariaDB schema.

## Source Alignment

The schema is aligned to:
- API families and contracts for Vehicles, Appraisals, Inspections, Comparables, Valuation, Reports, and Admin Configuration.
- DDS v1.0 architecture and implementation blueprint.
- API ↔ DB ↔ Repository Mapping Matrix anti-drift rules.
- OpenAPI v1.0 request/response contracts.

## Design Rules

1. All primary IDs are `CHAR(36)` GUIDs.
2. `condition_scores` is the authoritative table for inspection scoring.
3. Scores use `score_0_to_5 DECIMAL(3,2)`.
4. Canonical systems use fixed `system_number`, `system_code`, and `system_key`.
5. Valuation runs are immutable. Corrections require a new valuation run.
6. Repository SQL must use explicit column names; no `SELECT *`.
7. Schema changes require DDS, API spec, mapping matrix, SQL, and integration test updates.

---

## Mermaid ERD

```mermaid
erDiagram
    vehicles ||--o{ appraisals : has
    appraisals ||--o{ appraisal_status_history : tracks
    appraisals ||--o{ inspections : has
    appraisals ||--o{ comparable_sales : has
    appraisals ||--o{ valuation_runs : has
    appraisals ||--o{ appraisal_reports : produces

    system_config_versions ||--o{ system_weights : versions
    system_config_versions ||--o{ inspection_templates : versions
    system_config_versions ||--o{ red_flag_rules : versions

    inspection_templates ||--o{ inspection_template_items : contains
    inspection_templates ||--o{ inspections : used_by

    inspections ||--o{ condition_scores : owns
    inspections ||--o{ inspection_red_flags : flags

    condition_scores ||--o{ inspection_red_flags : may_reference
    red_flag_rules ||--o{ inspection_red_flags : instantiates

    inspections ||--o{ valuation_runs : input_to
    valuation_runs ||--o{ valuation_comparable_links : uses
    comparable_sales ||--o{ valuation_comparable_links : linked
    valuation_runs ||--o{ valuation_trace_lines : explains
    valuation_runs ||--o{ appraisal_reports : supports

    vehicles {
        char36 vehicle_id PK
        varchar vin UK
        int year
        varchar make
        varchar model
        varchar trim
        varchar body_style
        varchar engine
        varchar transmission
        varchar drivetrain
        int mileage
        varchar title_status
        boolean is_deleted
        datetime created_at_utc
        datetime updated_at_utc
    }

    appraisals {
        char36 appraisal_id PK
        char36 vehicle_id FK
        varchar status
        varchar requested_by
        varchar assigned_to
        text notes
        int row_version
        datetime created_at_utc
        datetime updated_at_utc
    }

    inspections {
        char36 inspection_id PK
        char36 appraisal_id FK
        char36 template_id FK
        varchar vehicle_type
        varchar status
        text notes
        boolean is_deleted
        datetime created_at_utc
        datetime updated_at_utc
    }

    condition_scores {
        char36 condition_score_id PK
        char36 inspection_id FK
        char36 appraisal_id FK
        int system_number
        varchar system_code
        varchar system_key
        decimal score_0_to_5
        decimal weight
        decimal weighted_value
        boolean is_red_flag
        text notes
        datetime created_at_utc
        datetime updated_at_utc
    }

    comparable_sales {
        char36 comparable_id PK
        char36 appraisal_id FK
        int year
        varchar make
        varchar model
        decimal sale_price
        date sale_date
        varchar source
        text source_listing_url
        decimal overall_condition_score
        boolean is_deleted
    }

    valuation_runs {
        char36 valuation_run_id PK
        char36 appraisal_id FK
        char36 inspection_id FK
        varchar engine_version
        varchar rubric_version
        varchar ruleset_version
        decimal condition_score
        varchar condition_tier
        decimal tier_multiplier
        decimal median_comparable_value
        decimal red_flag_modifier
        decimal confidence_score
        decimal confidence_modifier
        decimal final_value
        decimal value_low
        decimal value_high
        varchar status
        datetime created_at_utc
    }

    valuation_trace_lines {
        char36 trace_id PK
        char36 valuation_run_id FK
        int sort_order
        varchar type
        varchar trace_key
        decimal amount
        decimal factor
        text message
        varchar evidence_ref
        datetime created_at_utc
    }

    appraisal_reports {
        char36 report_id PK
        char36 appraisal_id FK
        char36 valuation_run_id FK
        varchar template_key
        varchar report_format
        varchar report_status
        text storage_uri
        text download_url
        datetime created_at_utc
        datetime finalized_at_utc
        datetime locked_at_utc
    }

    system_config_versions {
        char36 config_version_id PK
        varchar version_label UK
        varchar engine_version
        varchar rubric_version
        varchar ruleset_version
        varchar status
        datetime effective_from_utc
        datetime effective_to_utc
    }

    system_weights {
        char36 weight_id PK
        char36 config_version_id FK
        varchar vehicle_type
        int system_number
        varchar system_code
        varchar system_key
        decimal weight
        int version
        boolean is_active
    }

    inspection_templates {
        char36 template_id PK
        char36 config_version_id FK
        varchar vehicle_type
        int version
        varchar template_name
        varchar status
        boolean is_active
    }

    inspection_template_items {
        char36 item_id PK
        char36 template_id FK
        int system_number
        varchar system_code
        varchar system_key
        varchar item_key
        varchar item_name
        text description
        int display_order
        boolean is_required
    }

    red_flag_rules {
        char36 rule_id PK
        char36 config_version_id FK
        varchar vehicle_type
        int system_number
        varchar system_code
        varchar system_key
        varchar rule_key
        varchar severity
        text description
        decimal modifier
        int version
        boolean is_active
    }
```

---

## Table Groups

### Core Lifecycle
- `vehicles`
- `appraisals`
- `appraisal_status_history`

### Inspection
- `inspections`
- `condition_scores`
- `inspection_red_flags`
- `inspection_templates`
- `inspection_template_items`

### Valuation
- `comparable_sales`
- `valuation_runs`
- `valuation_comparable_links`
- `valuation_trace_lines`

### Reports
- `appraisal_reports`

### Admin / Governance
- `system_config_versions`
- `system_weights`
- `red_flag_rules`
- `audit_log`

---

## Critical Schema Lock

`condition_scores` is the authoritative inspection scoring table.

Required columns:

```sql
condition_score_id
inspection_id
appraisal_id
system_number
system_code
system_key
score_0_to_5
weight
weighted_value
is_red_flag
notes
created_at_utc
updated_at_utc
```

---

## API-to-Table Mapping

| API Family | Primary Tables |
|---|---|
| Vehicles | `vehicles` |
| Appraisals | `appraisals`, `vehicles`, `appraisal_status_history` |
| Inspections | `inspections`, `condition_scores`, `inspection_red_flags` |
| Comparables | `comparable_sales` |
| Valuation | `valuation_runs`, `valuation_comparable_links`, `valuation_trace_lines` |
| Reports | `appraisal_reports` |
| Admin | `system_config_versions`, `system_weights`, `inspection_templates`, `inspection_template_items`, `red_flag_rules` |

---

## SQL Script

See: `ONE_Classics_Nexus_Database_Schema_v1.0.sql`

---

## Implementation Notes

- `weighted_value` is generated from `score_0_to_5 * weight`.
- `vw_inspection_condition_summary` provides the runtime condition index view.
- `vw_appraisal_latest_valuation` supports dashboard and appraisal detail screens.
- MariaDB `CHECK` constraints require MariaDB 10.2.1+ and are enforced in modern MariaDB versions.
- Application services must still validate score range, weight range, and 12-system completeness before persistence.
