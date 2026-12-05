-- Align the integration-test database with the current appraisal repository.
-- Apply only to the dedicated test database, not to production.
USE one_classics_nexus_test;

ALTER TABLE appraisals
	MODIFY COLUMN appraisal_type_id CHAR(36) NULL DEFAULT NULL,
	MODIFY COLUMN appraisal_status_id CHAR(36) NULL DEFAULT NULL,
	MODIFY COLUMN client_id CHAR(36) NULL DEFAULT NULL;

CREATE TABLE appraisal_subject_snapshots (
	appraisal_subject_snapshot_id CHAR(36) NOT NULL,
	appraisal_id CHAR(36) NOT NULL,
	vehicle_id CHAR(36) NOT NULL,
	vin VARCHAR(50) NULL,
	chassis_number VARCHAR(64) NULL,
	body_number VARCHAR(64) NULL,
	engine_number VARCHAR(64) NULL,
	year INT NOT NULL,
	make VARCHAR(100) NOT NULL,
	marque VARCHAR(100) NULL,
	model VARCHAR(100) NOT NULL,
	series_name VARCHAR(100) NULL,
	trim VARCHAR(100) NULL,
	body_style VARCHAR(100) NULL,
	engine VARCHAR(150) NULL,
	transmission VARCHAR(150) NULL,
	drivetrain VARCHAR(100) NULL,
	mileage INT NULL,
	odometer_unit VARCHAR(20) NULL,
	exterior_color VARCHAR(100) NULL,
	interior_color VARCHAR(100) NULL,
	title_status VARCHAR(50) NULL,
	authenticity_profile VARCHAR(100) NULL,
	originality_profile VARCHAR(100) NULL,
	restoration_level VARCHAR(100) NULL,
	documentation_level VARCHAR(100) NULL,
	ownership_notes TEXT NULL,
	snapshot_status VARCHAR(30) NOT NULL DEFAULT 'Draft',
	approved_by_user_id CHAR(36) NULL,
	approved_at_utc DATETIME(6) NULL,
	row_version BIGINT NOT NULL DEFAULT 1,
	created_at_utc DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
	updated_at_utc DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6) ON UPDATE CURRENT_TIMESTAMP(6),
	PRIMARY KEY (appraisal_subject_snapshot_id),
	UNIQUE KEY uq_appraisal_subject_snapshots_appraisal (appraisal_id),
	KEY idx_appraisal_subject_snapshots_vehicle (vehicle_id),
	KEY idx_appraisal_subject_snapshots_approved_by (approved_by_user_id),
	CONSTRAINT fk_appraisal_subject_snapshots_appraisal FOREIGN KEY (appraisal_id) REFERENCES appraisals (appraisal_id),
	CONSTRAINT fk_appraisal_subject_snapshots_vehicle FOREIGN KEY (vehicle_id) REFERENCES vehicles (vehicle_id),
	CONSTRAINT fk_appraisal_subject_snapshots_approved_by FOREIGN KEY (approved_by_user_id) REFERENCES users (user_id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
