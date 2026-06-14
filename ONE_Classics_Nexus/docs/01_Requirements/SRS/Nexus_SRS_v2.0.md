# ONE CLASSICS NEXUS  
## SOFTWARE REQUIREMENTS SPECIFICATION (SRS)  
### Version 2.0 — Complete, Numbered & Traceable

---

# 1. INTRODUCTION

## 1.1 Purpose
This Software Requirements Specification (SRS) defines the complete functional and non-functional requirements for the ONE Classics Nexus platform.

## 1.2 Scope
- Vehicle appraisal lifecycle
- Multi-type inspections (Standard, Custom, Classic)
- Deterministic valuation (AVM)
- Appraisal report generation
- Admin governance

## 1.3 System Principles
- Deterministic valuation
- Canonical 12-system model
- Version-controlled configuration
- Immutable valuation runs
- Admin-controlled changes

---

# 2. SYSTEM OVERVIEW

Client → Appraisal → Inspection → Condition Score → Tier → Valuation → Report

---

# 3. FUNCTIONAL REQUIREMENTS

## Inspection Engine
FR-INS-001 Implement 12-system model  
FR-INS-002 Create inspections  
FR-INS-003 Update scores/notes/red flags  
FR-INS-004 Retrieve inspection  
FR-INS-005 Soft delete  

## Scoring
FR-SCR-001 Store scores DECIMAL(3,2)  
FR-SCR-002 system_value = score × weight  
FR-SCR-003 condition_index = Σ(system_value) × 20  
FR-SCR-004 Enforce 0–5 bounds  

## Weights
FR-WGT-001 Support vehicle-type weights  
FR-WGT-002 Total = 1.00  
FR-WGT-003 Apply per type  

## Tiering
FR-TIER-001 Derive tier  
FR-TIER-002 Assign T1–T7  

## Valuation
FR-VAL-001 Apply valuation formula  
FR-VAL-002 Use median comps  
FR-VAL-003 Apply tier multiplier  
FR-VAL-004 Apply red flags  
FR-VAL-005 Apply confidence  
FR-VAL-006 Generate range  

## Reports
FR-RPT-001 Generate report  
FR-RPT-002 Include condition/value/market  
FR-RPT-003 Lifecycle Draft→Final  
FR-RPT-004 Lock finalized  

## Admin
FR-ADM-001 Admin UI  
FR-ADM-002 Admin-only changes  
FR-ADM-003 Version changes  
FR-ADM-004 Preserve history  
FR-ADM-005 Validate weights  

---

# 4. NON-FUNCTIONAL REQUIREMENTS

NFR-PERF-001 Valuation < 2s  
NFR-PERF-002 Save < 500ms  
NFR-SEC-001 JWT auth  
NFR-SEC-002 RBAC  
NFR-DATA-001 Integrity  
NFR-AUD-001 Audit logging  

---

# 5. DATA REQUIREMENTS

DATA-001 Condition scores  
DATA-002 Weights  
DATA-003 Valuation runs  
DATA-004 Trace lines  
DATA-005 Config versions  

---

# 6. API REQUIREMENTS

POST /inspections  
PATCH /inspections/{id}/scores  
POST /appraisals/{id}/valuation/run  
POST /reports  
GET /admin/system-config  
POST /admin/system-config  

---

# 7. TRACEABILITY MATRIX

| Req ID | Module |
|--------|--------|
| FR-INS-001 | Inspection |
| FR-SCR-002 | Scoring |
| FR-WGT-001 | Weights |
| FR-TIER-001 | Tier |
| FR-VAL-001 | Valuation |
| FR-RPT-001 | Reports |
| FR-ADM-001 | Admin |

---

# END
