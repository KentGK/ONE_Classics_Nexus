-- ============================================================================
-- ONE Classics Nexus
-- SQL Patch: Add chassis_number to vehicles
-- Version: 1.0
-- Target DB: MariaDB / one_classics_nexus
-- Purpose:
--   Aligns existing vehicles tables with the documented schema and repository.
--   The script is designed to be safe to rerun.
-- ============================================================================

SET @database_name = DATABASE();
SET @table_name = 'vehicles';

SELECT COUNT(*)
INTO @vehicles_table_exists
FROM information_schema.tables
WHERE table_schema = @database_name
  AND table_name = @table_name;

SELECT COUNT(*)
INTO @chassis_number_column_exists
FROM information_schema.columns
WHERE table_schema = @database_name
  AND table_name = @table_name
  AND column_name = 'chassis_number';

SET @add_chassis_number_sql = IF(
    @vehicles_table_exists = 1 AND @chassis_number_column_exists = 0,
    'ALTER TABLE `vehicles` ADD COLUMN `chassis_number` VARCHAR(64) NULL AFTER `vin`',
    'SELECT ''Skipped: vehicles table is missing or chassis_number already exists.'' AS message;'
);

PREPARE stmt FROM @add_chassis_number_sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;

SELECT COUNT(*)
INTO @chassis_number_index_exists
FROM information_schema.statistics
WHERE table_schema = @database_name
  AND table_name = @table_name
  AND index_name = 'idx_vehicles_chassis_number';

SET @add_chassis_number_index_sql = IF(
    @vehicles_table_exists = 1
    AND @chassis_number_index_exists = 0
    AND EXISTS (
        SELECT 1
        FROM information_schema.columns
        WHERE table_schema = @database_name
          AND table_name = @table_name
          AND column_name = 'chassis_number'
    ),
    'ALTER TABLE `vehicles` ADD INDEX `idx_vehicles_chassis_number` (`chassis_number`)',
    'SELECT ''Skipped: vehicles table is missing, chassis_number is missing, or the index already exists.'' AS message;'
);

PREPARE stmt FROM @add_chassis_number_index_sql;
EXECUTE stmt;
DEALLOCATE PREPARE stmt;
