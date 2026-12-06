# ONE Classics Nexus
# Repository Mapping Specification
**Version:** 1.0  
**Source Schema:** `Nexus_Full_Lock_Schema_v1.0.sql`  
**Prepared For:** Technical Lead, DBA, API Team, QA  
**Status:** Draft for Phase 1/2 implementation alignment  

---

## 1. Purpose

This specification maps the locked Nexus database schema to repository responsibilities, expected query operations, DTO/application dependencies, and validation checkpoints. It is intended to prevent schema drift between MariaDB tables, Dapper repositories, API contracts, and QA test cases.

## 2. Repository Mapping Rules

- Repositories must use `snake_case` database columns exactly as defined in the lock schema.
- Domain/Application models may use PascalCase properties, but Dapper SQL must alias columns when required.
- GUID identifiers are stored as `CHAR(36)` and should be passed to SQL as `guid.ToString()` unless a repository already has a tested conversion pattern.
- Insert, update, select, and delete SQL must be aligned to this mapping before API endpoints are considered stable.
- API contracts remain DTO-only; repositories do not return API DTOs directly.
- `condition_scores` is the canonical AVM 12-system condition input table.
- `valuation_runs` and `valuation_trace_lines` are the canonical valuation execution/audit tables.

## 3. Repository Inventory by Entity / Workstream

### 3.1 Vehicle

| Table | Recommended Repository | Responsibility |
|---|---|---|
| `vehicles` | `VehicleRepository` | Vehicle CRUD and valuation-ready vehicle profile persistence. |
| `vehicle_types` | `VehicleTypeRepository` | Vehicle type lookup: Standard, Custom, Classic, future types. |
| `vehicle_type_system_weights` | `VehicleTypeSystemWeightRepository` | Canonical vehicle-type scoring weight lookup. |

### 3.2 Client

| Table | Recommended Repository | Responsibility |
|---|---|---|
| `clients` | `ClientRepository` | Client master data CRUD. |
| `client_contacts` | `ClientContactRepository` | Client contact detail CRUD. |

### 3.3 Appraisal

| Table | Recommended Repository | Responsibility |
|---|---|---|
| `appraisal_requests` | `AppraisalRequestRepository` | Client/business appraisal request intake. |
| `appraisals` | `AppraisalRepository` | Appraisal lifecycle CRUD and status management. |
| `appraisal_assignments` | `AppraisalAssignmentRepository` | Staff assignment to appraisals. |

### 3.4 Inspection

| Table | Recommended Repository | Responsibility |
|---|---|---|
| `inspection_templates` | `InspectionTemplateRepository` | Inspection template header/version management. |
| `inspection_template_sections` | `InspectionTemplateSectionRepository` | 12-system section template definitions. |
| `inspection_template_items` | `InspectionTemplateItemRepository` | Template checklist item definitions. |
| `inspections` | `InspectionRepository` | Inspection header CRUD. |
| `inspection_section_scores` | `InspectionSectionScoreRepository` | Section-level inspection scoring when used for detailed templates. |
| `inspection_item_scores` | `InspectionItemScoreRepository` | Item-level inspection scoring. |
| `inspection_media` | `InspectionMediaRepository` | Inspection photo/document metadata. |
| `inspection_red_flags` | `InspectionRedFlagRepository` | Inspection red flag findings. |
| `condition_scores` | `ConditionScoreRepository` | Canonical AVM 12-system condition input table. |

### 3.5 Comparables

| Table | Recommended Repository | Responsibility |
|---|---|---|
| `comparable_sales` | `ComparableRepository` | Comparable sales CRUD and appraisal comp retrieval. |
| `comparable_adjustments` | `ComparableAdjustmentRepository` | Comparable valuation adjustment details. |

### 3.6 Valuation

| Table | Recommended Repository | Responsibility |
|---|---|---|
| `valuation_runs` | `ValuationRunRepository` | Valuation execution summary persistence. |
| `valuation_comparable_links` | `ValuationComparableLinkRepository` | Valuation-to-comparable contribution links. |
| `valuation_trace_lines` | `ValuationTraceRepository` | Explainability/audit trace line persistence. |

### 3.7 Reporting

| Table | Recommended Repository | Responsibility |
|---|---|---|
| `appraisal_reports` | `AppraisalReportRepository` | Report lifecycle metadata. |
| `report_exports` | `ReportExportRepository` | Generated file export metadata. |

### 3.8 Security / Admin

| Table | Recommended Repository | Responsibility |
|---|---|---|
| `users` | `UserRepository` | Identity / admin user access; future authentication support. |
| `roles` | `RoleRepository` | Role lookup and future authorization support. |
| `user_roles` | `UserRoleRepository` | User-role assignment mapping. |

## 4. Detailed Table-to-Repository Mapping

### 4.1 `users` → `UserRepository`

**Responsibility:** Identity / admin user access; future authentication support.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `user_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `email` | `VARCHAR(255) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `display_name` | `VARCHAR(150) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `first_name` | `VARCHAR(100) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `last_name` | `VARCHAR(100) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `auth_provider` | `VARCHAR(50) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `external_subject` | `VARCHAR(255) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `is_active` | `TINYINT(1) NOT NULL DEFAULT 1` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |
| `updated_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (user_id)`
- `UNIQUE KEY uq_users_email (email)`
- `KEY idx_users_active (is_active)`

#### Required Repository Operations

- `InsertAsync`
- `GetByIdAsync`
- `UpdateAsync as needed by workflow`
- `ListByParentIdAsync where table has a parent FK`

### 4.2 `roles` → `RoleRepository`

**Responsibility:** Role lookup and future authorization support.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `role_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `role_code` | `VARCHAR(50) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `role_name` | `VARCHAR(100) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `description` | `VARCHAR(255) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `is_system_role` | `TINYINT(1) NOT NULL DEFAULT 0` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (role_id)`
- `UNIQUE KEY uq_roles_code (role_code)`
- `UNIQUE KEY uq_roles_name (role_name)`

#### Required Repository Operations

- `GetByIdAsync`
- `GetAllAsync`
- `Seed/Upsert support for admin-controlled lookup data`

### 4.3 `user_roles` → `UserRoleRepository`

**Responsibility:** User-role assignment mapping.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `user_role_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `user_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `role_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `assigned_by_user_id` | `CHAR(36) NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `assigned_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Map explicitly in SELECT/INSERT/UPDATE. |

#### Keys / Indexes

- `PRIMARY KEY (user_role_id)`
- `UNIQUE KEY uq_user_roles_user_role (user_id, role_id)`
- `KEY idx_user_roles_user (user_id)`
- `KEY idx_user_roles_role (role_id)`
- `KEY idx_user_roles_assigned_by (assigned_by_user_id)`

#### Foreign Keys

- `CONSTRAINT fk_user_roles_user FOREIGN KEY (user_id) REFERENCES users(user_id)`
- `CONSTRAINT fk_user_roles_role FOREIGN KEY (role_id) REFERENCES roles(role_id)`
- `CONSTRAINT fk_user_roles_assigned_by FOREIGN KEY (assigned_by_user_id) REFERENCES users(user_id)`

#### Required Repository Operations

- `InsertAsync`
- `GetByIdAsync`
- `UpdateAsync as needed by workflow`
- `ListByParentIdAsync where table has a parent FK`

### 4.4 `clients` → `ClientRepository`

**Responsibility:** Client master data CRUD.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `client_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `client_type` | `VARCHAR(30) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `legal_name` | `VARCHAR(200) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `preferred_name` | `VARCHAR(200) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `status` | `VARCHAR(30) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `notes` | `TEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |
| `updated_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (client_id)`
- `KEY idx_clients_name (legal_name)`
- `KEY idx_clients_status (status)`

#### Required Repository Operations

- `InsertAsync`
- `GetByIdAsync`
- `UpdateAsync`
- `DeleteAsync or controlled delete policy`
- `List/Search as needed`

### 4.5 `client_contacts` → `ClientContactRepository`

**Responsibility:** Client contact detail CRUD.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `client_contact_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `client_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `contact_name` | `VARCHAR(200) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `contact_role` | `VARCHAR(50) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `email` | `VARCHAR(255) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `phone` | `VARCHAR(50) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `is_primary` | `TINYINT(1) NOT NULL DEFAULT 0` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |
| `updated_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (client_contact_id)`
- `KEY idx_client_contacts_client (client_id)`
- `KEY idx_client_contacts_primary (client_id, is_primary)`

#### Foreign Keys

- `CONSTRAINT fk_client_contacts_client FOREIGN KEY (client_id) REFERENCES clients(client_id)`

#### Required Repository Operations

- `InsertAsync`
- `GetByIdAsync`
- `UpdateAsync`
- `DeleteAsync or controlled delete policy`
- `List/Search as needed`

### 4.6 `vehicle_types` → `VehicleTypeRepository`

**Responsibility:** Vehicle type lookup: Standard, Custom, Classic, future types.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `vehicle_type_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `type_code` | `VARCHAR(30) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `type_name` | `VARCHAR(100) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `description` | `TEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `is_active` | `TINYINT(1) NOT NULL DEFAULT 1` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |
| `updated_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (vehicle_type_id)`
- `UNIQUE KEY uk_vehicle_types_code (type_code)`

#### Required Repository Operations

- `GetByIdAsync`
- `GetAllAsync`
- `Seed/Upsert support for admin-controlled lookup data`

### 4.7 `vehicle_type_system_weights` → `VehicleTypeSystemWeightRepository`

**Responsibility:** Canonical vehicle-type scoring weight lookup.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `vehicle_type_system_weight_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `vehicle_type_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `system_number` | `INT NOT NULL` | Critical locked AVM/scoring field; do not rename. |
| `system_code` | `VARCHAR(30) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `system_key` | `VARCHAR(50) NOT NULL` | Critical locked AVM/scoring field; do not rename. |
| `system_name` | `VARCHAR(100) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `weight` | `DECIMAL(9,6) NOT NULL` | Critical locked AVM/scoring field; do not rename. |
| `is_critical_system` | `TINYINT(1) NOT NULL DEFAULT 0` | Map explicitly in SELECT/INSERT/UPDATE. |
| `is_active` | `TINYINT(1) NOT NULL DEFAULT 1` | Map explicitly in SELECT/INSERT/UPDATE. |
| `effective_from_utc` | `DATETIME(6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `effective_to_utc` | `DATETIME(6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |
| `updated_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (vehicle_type_system_weight_id)`
- `UNIQUE KEY uk_vehicle_type_system_weights_type_system (vehicle_type_id, system_number)`
- `KEY idx_vehicle_type_system_weights_vehicle_type (vehicle_type_id)`
- `KEY idx_vehicle_type_system_weights_system_key (system_key)`

#### Foreign Keys

- `CONSTRAINT fk_vehicle_type_system_weights_vehicle_type FOREIGN KEY (vehicle_type_id) REFERENCES vehicle_types(vehicle_type_id)`

#### Required Repository Operations

- `GetByIdAsync`
- `GetAllAsync`
- `Seed/Upsert support for admin-controlled lookup data`

### 4.8 `vehicles` → `VehicleRepository`

**Responsibility:** Vehicle CRUD and valuation-ready vehicle profile persistence.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `vehicle_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `vehicle_type_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `vin` | `VARCHAR(50) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `year` | `INT NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `make` | `VARCHAR(100) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `model` | `VARCHAR(100) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `trim` | `VARCHAR(100) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `series_name` | `VARCHAR(100) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `body_style` | `VARCHAR(100) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `engine` | `VARCHAR(150) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `transmission` | `VARCHAR(150) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `drivetrain` | `VARCHAR(100) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `mileage` | `INT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `odometer_unit` | `varchar(20) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `exterior_color` | `VARCHAR(100) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `interior_color` | `VARCHAR(100) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `title_status` | `VARCHAR(50) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `ownership_notes` | `TEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |
| `updated_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (vehicle_id)`
- `UNIQUE KEY uq_vehicles_vin (vin)`
- `KEY idx_vehicles_make (make)`
- `KEY idx_vehicles_year (year)`
- `KEY idx_vehicles_vehicle_type (vehicle_type_id)`

#### Foreign Keys

- `CONSTRAINT fk_vehicles_vehicle_type FOREIGN KEY (vehicle_type_id) REFERENCES vehicle_types(vehicle_type_id)`

#### Required Repository Operations

- `InsertAsync`
- `GetByIdAsync`
- `UpdateAsync`
- `DeleteAsync or controlled delete policy`
- `List/Search as needed`

### 4.9 `inspection_templates` → `InspectionTemplateRepository`

**Responsibility:** Inspection template header/version management.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `inspection_template_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `template_code` | `VARCHAR(50) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `template_family` | `VARCHAR(30) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `template_name` | `VARCHAR(150) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `version_label` | `VARCHAR(30) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `description` | `TEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `total_system_count` | `INT NOT NULL DEFAULT 12` | Map explicitly in SELECT/INSERT/UPDATE. |
| `status` | `VARCHAR(30) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `effective_from_utc` | `DATETIME(6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `effective_to_utc` | `DATETIME(6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_by_user_id` | `CHAR(36) NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |
| `updated_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (inspection_template_id)`
- `KEY idx_inspection_templates_code (template_code)`
- `KEY idx_inspection_templates_family (template_family)`
- `KEY idx_inspection_templates_created_by (created_by_user_id)`

#### Foreign Keys

- `CONSTRAINT fk_inspection_templates_created_by FOREIGN KEY (created_by_user_id) REFERENCES users(user_id)`

#### Required Repository Operations

- `GetByIdAsync`
- `GetAllAsync`
- `Seed/Upsert support for admin-controlled lookup data`

### 4.10 `inspection_template_sections` → `InspectionTemplateSectionRepository`

**Responsibility:** 12-system section template definitions.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `inspection_template_section_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `inspection_template_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `system_number` | `INT NOT NULL` | Critical locked AVM/scoring field; do not rename. |
| `system_key` | `VARCHAR(50) NOT NULL` | Critical locked AVM/scoring field; do not rename. |
| `display_name` | `VARCHAR(150) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `description` | `TEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `weight` | `DECIMAL(9,6) NOT NULL` | Critical locked AVM/scoring field; do not rename. |
| `sort_order` | `INT NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (inspection_template_section_id)`
- `UNIQUE KEY uq_template_sections_template_system (inspection_template_id, system_number)`
- `KEY idx_template_sections_template (inspection_template_id)`
- `KEY idx_template_sections_system_key (system_key)`

#### Foreign Keys

- `CONSTRAINT fk_template_sections_template FOREIGN KEY (inspection_template_id) REFERENCES inspection_templates(inspection_template_id)`

#### Required Repository Operations

- `GetByIdAsync`
- `GetAllAsync`
- `Seed/Upsert support for admin-controlled lookup data`

### 4.11 `inspection_template_items` → `InspectionTemplateItemRepository`

**Responsibility:** Template checklist item definitions.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `inspection_template_item_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `inspection_template_section_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `item_key` | `VARCHAR(80) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `display_name` | `VARCHAR(200) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `help_text` | `TEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `response_type` | `VARCHAR(30) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `default_weight` | `DECIMAL(9,6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `allows_red_flag` | `TINYINT(1) NOT NULL DEFAULT 1` | Map explicitly in SELECT/INSERT/UPDATE. |
| `is_required` | `TINYINT(1) NOT NULL DEFAULT 0` | Map explicitly in SELECT/INSERT/UPDATE. |
| `sort_order` | `INT NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (inspection_template_item_id)`
- `UNIQUE KEY uq_template_items_section_key (inspection_template_section_id, item_key)`
- `KEY idx_template_items_section (inspection_template_section_id)`

#### Foreign Keys

- `CONSTRAINT fk_template_items_section FOREIGN KEY (inspection_template_section_id) REFERENCES inspection_template_sections(inspection_template_section_id)`

#### Required Repository Operations

- `GetByIdAsync`
- `GetAllAsync`
- `Seed/Upsert support for admin-controlled lookup data`

### 4.12 `appraisal_requests` → `AppraisalRequestRepository`

**Responsibility:** Client/business appraisal request intake.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `appraisal_request_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `client_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `requested_by_contact_id` | `CHAR(36) NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `created_appraisal_id` | `CHAR(36) NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `requested_service` | `VARCHAR(50) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `request_channel` | `VARCHAR(30) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `request_status` | `VARCHAR(30) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `intake_notes` | `TEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `requested_on_utc` | `DATETIME(6) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `target_due_date_utc` | `DATETIME(6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |
| `updated_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (appraisal_request_id)`
- `KEY idx_appraisal_requests_client (client_id)`
- `KEY idx_appraisal_requests_status (request_status)`
- `KEY fk_appraisal_requests_contact (requested_by_contact_id)`
- `KEY fk_appraisal_requests_created_appraisal (created_appraisal_id)`

#### Foreign Keys

- `CONSTRAINT fk_appraisal_requests_client FOREIGN KEY (client_id) REFERENCES clients(client_id)`
- `CONSTRAINT fk_appraisal_requests_contact FOREIGN KEY (requested_by_contact_id) REFERENCES client_contacts(client_contact_id)`

#### Required Repository Operations

- `InsertAsync`
- `GetByIdAsync`
- `UpdateAsync as needed by workflow`
- `ListByParentIdAsync where table has a parent FK`

### 4.13 `appraisals` → `AppraisalRepository`

**Responsibility:** Appraisal lifecycle CRUD and status management.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `appraisal_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `appraisal_number` | `VARCHAR(50) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `appraisal_request_id` | `CHAR(36) NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `vehicle_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `client_id` | `CHAR(36) NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `assigned_appraiser_id` | `CHAR(36) NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `assigned_reviewer_id` | `CHAR(36) NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `appraisal_type` | `VARCHAR(50) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `status` | `VARCHAR(30) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `intake_status` | `VARCHAR(30) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `inspection_status` | `VARCHAR(30) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `valuation_status` | `VARCHAR(30) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `report_status` | `VARCHAR(30) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `effective_date_utc` | `DATETIME(6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `row_version` | `BIGINT NOT NULL DEFAULT 1` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |
| `updated_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (appraisal_id)`
- `UNIQUE KEY uq_appraisals_number (appraisal_number)`
- `KEY idx_appraisals_vehicle (vehicle_id)`
- `KEY idx_appraisals_client (client_id)`
- `KEY idx_appraisals_status (status)`
- `KEY fk_appraisals_request (appraisal_request_id)`
- `KEY fk_appraisals_assigned_appraiser (assigned_appraiser_id)`
- `KEY fk_appraisals_assigned_reviewer (assigned_reviewer_id)`

#### Foreign Keys

- `CONSTRAINT fk_appraisals_vehicle FOREIGN KEY (vehicle_id) REFERENCES vehicles(vehicle_id)`
- `CONSTRAINT fk_appraisals_client FOREIGN KEY (client_id) REFERENCES clients(client_id)`
- `CONSTRAINT fk_appraisals_request FOREIGN KEY (appraisal_request_id) REFERENCES appraisal_requests(appraisal_request_id)`
- `CONSTRAINT fk_appraisals_assigned_appraiser FOREIGN KEY (assigned_appraiser_id) REFERENCES users(user_id)`
- `CONSTRAINT fk_appraisals_assigned_reviewer FOREIGN KEY (assigned_reviewer_id) REFERENCES users(user_id)`

#### Required Repository Operations

- `InsertAsync`
- `GetByIdAsync`
- `UpdateAsync`
- `DeleteAsync or controlled delete policy`
- `List/Search as needed`

### 4.14 `appraisal_assignments` → `AppraisalAssignmentRepository`

**Responsibility:** Staff assignment to appraisals.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `appraisal_assignment_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `appraisal_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `user_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `assignment_role` | `VARCHAR(30) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `assignment_status` | `VARCHAR(30) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `assigned_at_utc` | `DATETIME(6) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `released_at_utc` | `DATETIME(6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `notes` | `TEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |

#### Keys / Indexes

- `PRIMARY KEY (appraisal_assignment_id)`
- `KEY idx_appraisal_assignments_appraisal (appraisal_id)`
- `KEY idx_appraisal_assignments_user (user_id)`
- `KEY idx_appraisal_assignments_active (appraisal_id, assignment_status)`

#### Foreign Keys

- `CONSTRAINT fk_appraisal_assignments_appraisal FOREIGN KEY (appraisal_id) REFERENCES appraisals(appraisal_id)`
- `CONSTRAINT fk_appraisal_assignments_user FOREIGN KEY (user_id) REFERENCES users(user_id)`

#### Required Repository Operations

- `InsertAsync`
- `GetByIdAsync`
- `UpdateAsync as needed by workflow`
- `ListByParentIdAsync where table has a parent FK`

### 4.15 `inspections` → `InspectionRepository`

**Responsibility:** Inspection header CRUD.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `inspection_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `appraisal_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `inspection_template_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `inspected_by_user_id` | `CHAR(36) NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `inspection_type` | `VARCHAR(30) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `status` | `VARCHAR(30) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `inspection_location` | `VARCHAR(255) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `inspected_on_utc` | `DATETIME(6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `summary_notes` | `TEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |
| `updated_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (inspection_id)`
- `KEY idx_inspections_appraisal (appraisal_id)`
- `KEY idx_inspections_template (inspection_template_id)`
- `KEY idx_inspections_user (inspected_by_user_id)`
- `KEY idx_inspections_status (status)`

#### Foreign Keys

- `CONSTRAINT fk_inspections_appraisal FOREIGN KEY (appraisal_id) REFERENCES appraisals(appraisal_id)`
- `CONSTRAINT fk_inspections_template FOREIGN KEY (inspection_template_id) REFERENCES inspection_templates(inspection_template_id)`
- `CONSTRAINT fk_inspections_user FOREIGN KEY (inspected_by_user_id) REFERENCES users(user_id)`

#### Required Repository Operations

- `InsertAsync`
- `GetByIdAsync`
- `UpdateAsync`
- `DeleteAsync or controlled delete policy`
- `List/Search as needed`

### 4.16 `inspection_section_scores` → `InspectionSectionScoreRepository`

**Responsibility:** Section-level inspection scoring when used for detailed templates.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `inspection_section_score_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `inspection_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `appraisal_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `inspection_template_section_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `system_number` | `INT NOT NULL` | Critical locked AVM/scoring field; do not rename. |
| `system_key` | `VARCHAR(50) NOT NULL` | Critical locked AVM/scoring field; do not rename. |
| `score_0_to_5` | `DECIMAL(4,2) NOT NULL` | Critical locked AVM/scoring field; do not rename. |
| `normalized_score_0_to_100` | `DECIMAL(6,2) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `weight` | `DECIMAL(9,6) NOT NULL` | Critical locked AVM/scoring field; do not rename. |
| `weighted_score` | `DECIMAL(12,6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `red_flag_count` | `INT NOT NULL DEFAULT 0` | Map explicitly in SELECT/INSERT/UPDATE. |
| `notes` | `TEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |
| `updated_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (inspection_section_score_id)`
- `UNIQUE KEY uq_section_scores_inspection_system (inspection_id, system_number)`
- `KEY idx_section_scores_appraisal (appraisal_id)`
- `KEY idx_section_scores_inspection (inspection_id)`
- `KEY idx_section_scores_section (inspection_template_section_id)`

#### Foreign Keys

- `CONSTRAINT fk_section_scores_appraisal FOREIGN KEY (appraisal_id) REFERENCES appraisals(appraisal_id)`
- `CONSTRAINT fk_section_scores_inspection FOREIGN KEY (inspection_id) REFERENCES inspections(inspection_id)`
- `CONSTRAINT fk_section_scores_section FOREIGN KEY (inspection_template_section_id) REFERENCES inspection_template_sections(inspection_template_section_id)`

#### Required Repository Operations

- `InsertAsync`
- `GetByIdAsync`
- `UpdateAsync as needed by workflow`
- `ListByParentIdAsync where table has a parent FK`

### 4.17 `inspection_item_scores` → `InspectionItemScoreRepository`

**Responsibility:** Item-level inspection scoring.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `inspection_item_score_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `inspection_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `appraisal_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `inspection_template_section_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `inspection_template_item_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `system_number` | `INT NOT NULL` | Critical locked AVM/scoring field; do not rename. |
| `item_key` | `VARCHAR(80) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `score_0_to_5` | `DECIMAL(4,2) NULL` | Critical locked AVM/scoring field; do not rename. |
| `boolean_response` | `TINYINT(1) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `numeric_response` | `DECIMAL(18,4) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `text_response` | `TEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `is_red_flag` | `TINYINT(1) NOT NULL DEFAULT 0` | Critical locked AVM/scoring field; do not rename. |
| `evidence_note` | `TEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |
| `updated_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (inspection_item_score_id)`
- `KEY idx_item_scores_appraisal (appraisal_id)`
- `KEY idx_item_scores_inspection (inspection_id)`
- `KEY idx_item_scores_section (inspection_template_section_id)`
- `KEY idx_item_scores_item (inspection_template_item_id)`

#### Foreign Keys

- `CONSTRAINT fk_item_scores_appraisal FOREIGN KEY (appraisal_id) REFERENCES appraisals(appraisal_id)`
- `CONSTRAINT fk_item_scores_inspection FOREIGN KEY (inspection_id) REFERENCES inspections(inspection_id)`
- `CONSTRAINT fk_item_scores_section FOREIGN KEY (inspection_template_section_id) REFERENCES inspection_template_sections(inspection_template_section_id)`
- `CONSTRAINT fk_item_scores_item FOREIGN KEY (inspection_template_item_id) REFERENCES inspection_template_items(inspection_template_item_id)`

#### Required Repository Operations

- `InsertAsync`
- `GetByIdAsync`
- `UpdateAsync as needed by workflow`
- `ListByParentIdAsync where table has a parent FK`

### 4.18 `inspection_media` → `InspectionMediaRepository`

**Responsibility:** Inspection photo/document metadata.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `inspection_media_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `inspection_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `appraisal_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `inspection_template_section_id` | `CHAR(36) NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `inspection_template_item_id` | `CHAR(36) NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `media_type` | `VARCHAR(20) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `storage_provider` | `VARCHAR(50) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `storage_path` | `VARCHAR(500) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `file_name` | `VARCHAR(255) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `file_extension` | `VARCHAR(20) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `mime_type` | `VARCHAR(100) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `caption` | `VARCHAR(255) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `content_hash` | `VARCHAR(128) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `sort_order` | `INT NOT NULL DEFAULT 0` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (inspection_media_id)`
- `KEY idx_inspection_media_appraisal (appraisal_id)`
- `KEY idx_inspection_media_inspection (inspection_id)`
- `KEY idx_inspection_media_section (inspection_template_section_id)`
- `KEY idx_inspection_media_item (inspection_template_item_id)`

#### Foreign Keys

- `CONSTRAINT fk_inspection_media_appraisal FOREIGN KEY (appraisal_id) REFERENCES appraisals(appraisal_id)`
- `CONSTRAINT fk_inspection_media_inspection FOREIGN KEY (inspection_id) REFERENCES inspections(inspection_id)`
- `CONSTRAINT fk_inspection_media_section FOREIGN KEY (inspection_template_section_id) REFERENCES inspection_template_sections(inspection_template_section_id)`
- `CONSTRAINT fk_inspection_media_item FOREIGN KEY (inspection_template_item_id) REFERENCES inspection_template_items(inspection_template_item_id)`

#### Required Repository Operations

- `InsertAsync`
- `GetByIdAsync`
- `UpdateAsync as needed by workflow`
- `ListByParentIdAsync where table has a parent FK`

### 4.19 `inspection_red_flags` → `InspectionRedFlagRepository`

**Responsibility:** Inspection red flag findings.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `inspection_red_flag_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `inspection_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `appraisal_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `inspection_template_section_id` | `CHAR(36) NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `inspection_template_item_id` | `CHAR(36) NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `system_number` | `INT NULL` | Critical locked AVM/scoring field; do not rename. |
| `red_flag_code` | `VARCHAR(50) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `title` | `VARCHAR(150) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `description` | `TEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `severity` | `VARCHAR(20) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `penalty_factor` | `DECIMAL(8,4) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `requires_manual_review` | `TINYINT(1) NOT NULL DEFAULT 0` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (inspection_red_flag_id)`
- `KEY idx_red_flags_appraisal (appraisal_id)`
- `KEY idx_red_flags_inspection (inspection_id)`
- `KEY idx_red_flags_section (inspection_template_section_id)`
- `KEY idx_red_flags_item (inspection_template_item_id)`
- `KEY idx_red_flags_severity (severity)`

#### Foreign Keys

- `CONSTRAINT fk_red_flags_appraisal FOREIGN KEY (appraisal_id) REFERENCES appraisals(appraisal_id)`
- `CONSTRAINT fk_red_flags_inspection FOREIGN KEY (inspection_id) REFERENCES inspections(inspection_id)`
- `CONSTRAINT fk_red_flags_section FOREIGN KEY (inspection_template_section_id) REFERENCES inspection_template_sections(inspection_template_section_id)`
- `CONSTRAINT fk_red_flags_item FOREIGN KEY (inspection_template_item_id) REFERENCES inspection_template_items(inspection_template_item_id)`

#### Required Repository Operations

- `InsertAsync`
- `GetByIdAsync`
- `UpdateAsync as needed by workflow`
- `ListByParentIdAsync where table has a parent FK`

### 4.20 `condition_scores` → `ConditionScoreRepository`

**Responsibility:** Canonical AVM 12-system condition input table.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `condition_score_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `inspection_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `system_number` | `INT NOT NULL` | Critical locked AVM/scoring field; do not rename. |
| `system_key` | `VARCHAR(50) NOT NULL` | Critical locked AVM/scoring field; do not rename. |
| `score_0_to_5` | `DECIMAL(3,2) NOT NULL` | Critical locked AVM/scoring field; do not rename. |
| `weight` | `DECIMAL(6,4) NOT NULL` | Critical locked AVM/scoring field; do not rename. |
| `is_red_flag` | `TINYINT(1) NOT NULL DEFAULT 0` | Critical locked AVM/scoring field; do not rename. |
| `notes` | `TEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |
| `updated_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (condition_score_id)`
- `UNIQUE KEY uk_inspection_system (inspection_id, system_number)`
- `KEY idx_inspection (inspection_id)`

#### Foreign Keys

- `CONSTRAINT fk_condition_scores_inspection FOREIGN KEY (inspection_id) REFERENCES inspections(inspection_id) ON DELETE CASCADE`

#### Required Repository Operations

- `SaveScoresAsync / UpsertByInspectionAsync`
- `GetByInspectionIdAsync`
- `DeleteByInspectionIdAsync for replacement workflows`

### 4.21 `comparable_sales` → `ComparableRepository`

**Responsibility:** Comparable sales CRUD and appraisal comp retrieval.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `comparable_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `appraisal_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `year` | `INT NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `make` | `VARCHAR(100) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `model` | `VARCHAR(100) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `trim` | `VARCHAR(100) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `series` | `VARCHAR(100) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `body_style` | `VARCHAR(100) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `engine` | `VARCHAR(150) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `transmission` | `VARCHAR(150) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `drivetrain` | `VARCHAR(100) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `mileage` | `INT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `exterior_color` | `VARCHAR(100) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `interior_color` | `VARCHAR(100) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `originality_level` | `VARCHAR(50) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `restoration_level` | `VARCHAR(50) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `matching_numbers` | `VARCHAR(30) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `documentation_level` | `VARCHAR(50) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `title_status` | `VARCHAR(50) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `source` | `VARCHAR(100) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `source_listing_url` | `VARCHAR(500) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `venue_type` | `VARCHAR(50) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `sale_type` | `VARCHAR(30) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `sale_date_utc` | `DATETIME(6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `sale_price` | `DECIMAL(18,2) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `asking_price` | `DECIMAL(18,2) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `currency_code` | `VARCHAR(10) NOT NULL DEFAULT 'USD'` | Map explicitly in SELECT/INSERT/UPDATE. |
| `location_city` | `VARCHAR(100) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `location_state` | `VARCHAR(100) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `overall_condition_score` | `DECIMAL(6,2) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `condition_summary` | `VARCHAR(255) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `authenticity_score` | `DECIMAL(6,2) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `has_red_flags` | `TINYINT(1) NOT NULL DEFAULT 0` | Map explicitly in SELECT/INSERT/UPDATE. |
| `notes` | `TEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |
| `updated_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (comparable_id)`
- `KEY idx_comparable_sales_appraisal (appraisal_id)`
- `KEY idx_comparable_sales_lookup (year, make, model)`
- `KEY idx_comparable_sales_sale_date (sale_date_utc)`

#### Foreign Keys

- `CONSTRAINT fk_comparable_sales_appraisal FOREIGN KEY (appraisal_id) REFERENCES appraisals(appraisal_id)`

#### Required Repository Operations

- `InsertAsync`
- `GetByIdAsync`
- `UpdateAsync`
- `DeleteAsync or controlled delete policy`
- `List/Search as needed`

### 4.22 `comparable_adjustments` → `ComparableAdjustmentRepository`

**Responsibility:** Comparable valuation adjustment details.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `comparable_adjustment_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `comparable_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `adjustment_category` | `VARCHAR(50) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `adjustment_key` | `VARCHAR(80) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `adjustment_delta` | `DECIMAL(18,2) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `adjustment_factor` | `DECIMAL(12,6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `rationale` | `TEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `sort_order` | `INT NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (comparable_adjustment_id)`
- `KEY idx_comparable_adjustments_comp (comparable_id)`

#### Foreign Keys

- `CONSTRAINT fk_comparable_adjustments_comp FOREIGN KEY (comparable_id) REFERENCES comparable_sales(comparable_id)`

#### Required Repository Operations

- `InsertAsync`
- `GetByIdAsync`
- `UpdateAsync as needed by workflow`
- `ListByParentIdAsync where table has a parent FK`

### 4.23 `valuation_runs` → `ValuationRunRepository`

**Responsibility:** Valuation execution summary persistence.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `valuation_run_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `appraisal_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `valuation_status` | `VARCHAR(30) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `engine_version` | `VARCHAR(50) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `rubric_version` | `VARCHAR(50) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `ruleset_version` | `VARCHAR(50) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `condition_index` | `DECIMAL(12,6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `market_factor` | `DECIMAL(12,6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `red_flag_factor` | `DECIMAL(12,6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `confidence_score` | `DECIMAL(12,6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `confidence_band` | `VARCHAR(20) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `value_low` | `DECIMAL(18,2) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `final_value` | `DECIMAL(18,2) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `value_high` | `DECIMAL(18,2) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `manual_review_required` | `TINYINT(1) NOT NULL DEFAULT 0` | Map explicitly in SELECT/INSERT/UPDATE. |
| `run_notes` | `TEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (valuation_run_id)`
- `KEY idx_valuation_runs_appraisal (appraisal_id)`
- `KEY idx_valuation_runs_status (valuation_status)`
- `KEY idx_valuation_runs_created_at_utc (created_at_utc)`

#### Foreign Keys

- `CONSTRAINT fk_valuation_runs_appraisal FOREIGN KEY (appraisal_id) REFERENCES appraisals(appraisal_id)`

#### Required Repository Operations

- `InsertRunAsync`
- `GetByIdAsync`
- `GetByAppraisalIdAsync`
- `MarkStatusAsync if async execution is introduced`

### 4.24 `valuation_comparable_links` → `ValuationComparableLinkRepository`

**Responsibility:** Valuation-to-comparable contribution links.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `valuation_comparable_link_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `valuation_run_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `comparable_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `selection_rank` | `INT NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `similarity_score` | `DECIMAL(12,6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `weighting_factor` | `DECIMAL(12,6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `adjusted_price` | `DECIMAL(18,2) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `was_included_in_median` | `TINYINT(1) NOT NULL DEFAULT 0` | Map explicitly in SELECT/INSERT/UPDATE. |
| `notes` | `TEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (valuation_comparable_link_id)`
- `UNIQUE KEY uq_valuation_comparable_links_run_comp (valuation_run_id, comparable_id)`
- `KEY idx_valuation_comparable_links_run (valuation_run_id)`
- `KEY idx_valuation_comparable_links_comp (comparable_id)`

#### Foreign Keys

- `CONSTRAINT fk_valuation_comparable_links_run FOREIGN KEY (valuation_run_id) REFERENCES valuation_runs(valuation_run_id)`
- `CONSTRAINT fk_valuation_comparable_links_comp FOREIGN KEY (comparable_id) REFERENCES comparable_sales(comparable_id)`

#### Required Repository Operations

- `InsertAsync`
- `GetByIdAsync`
- `UpdateAsync as needed by workflow`
- `ListByParentIdAsync where table has a parent FK`

### 4.25 `valuation_trace_lines` → `ValuationTraceRepository`

**Responsibility:** Explainability/audit trace line persistence.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `valuation_trace_line_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `valuation_run_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `sort_order` | `INT NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `trace_type` | `VARCHAR(30) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `trace_key` | `VARCHAR(80) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `amount` | `DECIMAL(18,4) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `factor` | `DECIMAL(18,6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `message` | `VARCHAR(1000) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `evidence_ref` | `VARCHAR(255) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (valuation_trace_line_id)`
- `KEY idx_valuation_trace_lines_run (valuation_run_id)`
- `UNIQUE KEY uq_valuation_trace_lines_order (valuation_run_id, sort_order)`

#### Foreign Keys

- `CONSTRAINT fk_valuation_trace_lines_run FOREIGN KEY (valuation_run_id) REFERENCES valuation_runs(valuation_run_id)`

#### Required Repository Operations

- `InsertTraceLinesAsync`
- `GetByRunIdAsync`
- `DeleteByRunIdAsync only during rollback/test reset`

### 4.26 `appraisal_reports` → `AppraisalReportRepository`

**Responsibility:** Report lifecycle metadata.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `appraisal_report_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `appraisal_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `valuation_run_id` | `CHAR(36) NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `report_type` | `VARCHAR(50) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `report_version` | `VARCHAR(50) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `template_name` | `VARCHAR(150) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `report_status` | `VARCHAR(30) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `narrative_snapshot` | `MEDIUMTEXT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `generated_by_user_id` | `CHAR(36) NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `generated_on_utc` | `DATETIME(6) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `created_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |
| `updated_at_utc` | `DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6)` | Timestamp column; set from application or DB default consistently. |

#### Keys / Indexes

- `PRIMARY KEY (appraisal_report_id)`
- `KEY idx_appraisal_reports_appraisal (appraisal_id)`
- `KEY idx_appraisal_reports_run (valuation_run_id)`
- `KEY fk_appraisal_reports_user (generated_by_user_id)`

#### Foreign Keys

- `CONSTRAINT fk_appraisal_reports_appraisal FOREIGN KEY (appraisal_id) REFERENCES appraisals(appraisal_id)`
- `CONSTRAINT fk_appraisal_reports_run FOREIGN KEY (valuation_run_id) REFERENCES valuation_runs(valuation_run_id)`
- `CONSTRAINT fk_appraisal_reports_user FOREIGN KEY (generated_by_user_id) REFERENCES users(user_id)`

#### Required Repository Operations

- `InsertAsync`
- `GetByIdAsync`
- `UpdateAsync as needed by workflow`
- `ListByParentIdAsync where table has a parent FK`

### 4.27 `report_exports` → `ReportExportRepository`

**Responsibility:** Generated file export metadata.

#### Columns

| Column | Definition | Repository Mapping Notes |
|---|---|---|
| `report_export_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `appraisal_report_id` | `CHAR(36) NOT NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `export_format` | `VARCHAR(20) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `export_status` | `VARCHAR(30) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `storage_provider` | `VARCHAR(50) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `storage_path` | `VARCHAR(500) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `file_name` | `VARCHAR(255) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `file_size_bytes` | `BIGINT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `checksum_sha256` | `VARCHAR(64) NULL` | Map explicitly in SELECT/INSERT/UPDATE. |
| `exported_by_user_id` | `CHAR(36) NULL` | GUID/foreign key column; pass as CHAR(36) string where applicable. |
| `exported_on_utc` | `DATETIME(6) NOT NULL` | Map explicitly in SELECT/INSERT/UPDATE. |

#### Keys / Indexes

- `PRIMARY KEY (report_export_id)`
- `KEY idx_report_exports_report (appraisal_report_id)`
- `KEY idx_report_exports_user (exported_by_user_id)`

#### Foreign Keys

- `CONSTRAINT fk_report_exports_report FOREIGN KEY (appraisal_report_id) REFERENCES appraisal_reports(appraisal_report_id)`
- `CONSTRAINT fk_report_exports_user FOREIGN KEY (exported_by_user_id) REFERENCES users(user_id)`

#### Required Repository Operations

- `InsertAsync`
- `GetByIdAsync`
- `UpdateAsync as needed by workflow`
- `ListByParentIdAsync where table has a parent FK`

## 5. High-Priority Implementation Mapping

### 5.1 VehicleRepository

**Phase 1 Status:** Active / Partially validated. POST, GET, and PUT have been QA-executed successfully. DELETE remains an open action item.

**Canonical table:** `vehicles`

**Required API endpoints:**

- `POST /api/vehicles` → `VehicleRepository.InsertAsync`
- `GET /api/vehicles/{id}` → `VehicleRepository.GetByIdAsync`
- `PUT /api/vehicles/{id}` → `VehicleRepository.UpdateAsync`
- `DELETE /api/vehicles/{id}` → `VehicleRepository.DeleteAsync` *(to be implemented)*

**Repository contract recommendation:**

```csharp
Task<Vehicle> InsertAsync(Vehicle vehicle, CancellationToken cancellationToken = default);
Task<Vehicle?> GetByIdAsync(Guid vehicleId, CancellationToken cancellationToken = default);
Task<Vehicle?> UpdateAsync(Vehicle vehicle, CancellationToken cancellationToken = default);
Task<bool> DeleteAsync(Guid vehicleId, CancellationToken cancellationToken = default);
```

**Column alignment checkpoint:** The repository INSERT must use only columns present in `vehicles`. If new valuation-ready vehicle fields are introduced, update both the table and repository contract in the same change set.

### 5.2 AppraisalRepository

**Canonical tables:** `appraisal_requests`, `appraisals`, `appraisal_assignments`

**Required endpoints:**

- `POST /api/appraisals`
- `GET /api/appraisals/{id}`
- `PUT /api/appraisals/{id}`

**Key implementation considerations:**

- Validate `vehicle_id` exists before creating an appraisal.
- Use `row_version` if optimistic concurrency is enabled.
- Align appraisal status values to the BA-approved workflow.

### 5.3 InspectionRepository

**Canonical tables:** `inspections`, `condition_scores`, plus optional detailed section/item/media/red-flag tables.

**Required endpoints:**

- `POST /api/inspections`
- `GET /api/inspections/{id}`
- `PUT /api/inspections/{id}`
- `PUT /api/inspections/{id}/scores`

**Critical lock rule:** `condition_scores` is authoritative for AVM 12-system scoring. Repository methods must preserve `system_number`, `system_key`, `score_0_to_5`, `weight`, `is_red_flag`, and `notes`.

### 5.4 ComparableRepository

**Canonical tables:** `comparable_sales`, `comparable_adjustments`

**Required endpoints:**

- `POST /api/appraisals/{id}/comparables`
- `GET /api/appraisals/{id}/comparables`
- `PUT /api/comparables/{id}`

**Key implementation considerations:**

- Comparables must link to `appraisal_id`.
- Adjustment records should be persisted separately when traceable valuation adjustments are produced.
- Similarity scores should be deterministic and engine-version traceable.

### 5.5 ValuationRunRepository and ValuationTraceRepository

**Canonical tables:** `valuation_runs`, `valuation_comparable_links`, `valuation_trace_lines`

**Required endpoints:**

- `POST /api/appraisals/{id}/valuation/run`
- `GET /api/appraisals/{id}/valuation/runs`
- `GET /api/valuation/runs/{id}`

**Traceability rule:** Every valuation run must persist trace lines. Valuation output is incomplete without `valuation_trace_lines`.

## 6. Validation and QA Checklist

| Area | Check | Expected Result |
|---|---|---|
| Schema | Repository INSERT columns exist in DB | No `Unknown column` errors |
| IDs | GUID parameters converted consistently | GET/PUT/DELETE find rows correctly |
| API | Invalid GUID returns 400 | Consistent ProblemDetails response |
| API | Missing row returns 404 | No internal exception |
| DB | FK references validated before insert | No orphan records |
| Valuation | Run persists valuation + trace | Auditable valuation output |
| Inspection | Exactly 12 canonical condition scores saved | Deterministic condition index input |

## 7. Open Repository Decisions

| ID | Decision | Options | Recommendation |
|---|---|---|---|
| RMD-001 | Vehicle delete behavior | Hard delete / Soft delete | Phase 1 hard delete; Phase 3 soft delete if audit retention required |
| RMD-002 | Repository return types | Entity / bool / DTO | Repositories return domain entities or bool for delete only; API services map to DTOs |
| RMD-003 | Lookup handling | Strings / lookup tables | Use lookup tables for Phase 2+; keep strings only where already locked |
| RMD-004 | Optimistic concurrency | No row version / row_version | Use `row_version` for appraisals and high-value aggregate updates |
| RMD-005 | Vehicle type required at create | Required / optional/default | Use default Standard vehicle type in Phase 1 unless API contract exposes VehicleTypeId |

## 8. Recommended Next Actions

1. Add `DeleteAsync` to Vehicle repository/API service/controller and validate DELETE vehicle endpoint.
2. Freeze `vehicles` schema and remove duplicate/retired columns such as `series` if no code uses it.
3. Generate Vehicle integration tests for POST/GET/PUT/DELETE plus validation cases.
4. Build Appraisal repository/API vertical slice next.
5. Build Inspection + `condition_scores` repository vertical slice after Appraisal is stable.

---

## Appendix A — Lock Schema Table Summary

| Table | Column Count | Index/Key Count | Foreign Key Count |
|---|---:|---:|---:|
| `users` | 10 | 3 | 0 |
| `roles` | 6 | 3 | 0 |
| `user_roles` | 5 | 5 | 3 |
| `clients` | 8 | 3 | 0 |
| `client_contacts` | 9 | 3 | 1 |
| `vehicle_types` | 7 | 2 | 0 |
| `vehicle_type_system_weights` | 13 | 4 | 1 |
| `vehicles` | 20 | 5 | 1 |
| `inspection_templates` | 13 | 4 | 1 |
| `inspection_template_sections` | 9 | 4 | 1 |
| `inspection_template_items` | 11 | 3 | 1 |
| `appraisal_requests` | 12 | 5 | 2 |
| `appraisals` | 17 | 8 | 5 |
| `appraisal_assignments` | 8 | 4 | 2 |
| `inspections` | 11 | 5 | 3 |
| `inspection_section_scores` | 14 | 5 | 3 |
| `inspection_item_scores` | 15 | 5 | 4 |
| `inspection_media` | 15 | 5 | 4 |
| `inspection_red_flags` | 13 | 6 | 4 |
| `condition_scores` | 10 | 3 | 1 |
| `comparable_sales` | 36 | 4 | 1 |
| `comparable_adjustments` | 9 | 2 | 1 |
| `valuation_runs` | 17 | 4 | 1 |
| `valuation_comparable_links` | 10 | 4 | 2 |
| `valuation_trace_lines` | 10 | 3 | 1 |
| `appraisal_reports` | 12 | 4 | 3 |
| `report_exports` | 11 | 3 | 2 |