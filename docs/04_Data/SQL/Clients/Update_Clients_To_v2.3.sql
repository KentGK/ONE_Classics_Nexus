-- Apply to an existing clients v2.2 table before running code that uses v2.3.
-- Client lifecycle statuses are Active, Inactive, and Merged.
-- Existing Archived clients are mapped to Merged as Archived is no longer supported.
UPDATE `clients`
SET `status` = 'Merged'
WHERE LOWER(`status`) = 'archived';

ALTER TABLE `clients`
  ADD CONSTRAINT `ck_clients_status`
	CHECK (`status` IN ('Active', 'Inactive', 'Merged'));
