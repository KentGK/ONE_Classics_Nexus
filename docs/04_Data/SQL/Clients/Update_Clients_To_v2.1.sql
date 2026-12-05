-- Apply to an existing clients v2.0 table before running code that uses v2.1.
-- MariaDB 10.5+. The column rename preserves existing status values.
ALTER TABLE `clients`
  CHANGE COLUMN `Status_Code` `status` varchar(20) NOT NULL DEFAULT 'Active',
  DROP INDEX `idx_clients_status_display`,
  ADD INDEX `idx_clients_display_name_status` (`display_name`, `status`),
  ADD INDEX `idx_clients_display_name_email` (`display_name`, `email`);
