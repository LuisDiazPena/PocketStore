-- Idempotent: creates the database and the two non-sa logins, and re-syncs their passwords on every run.
-- sqlcmd reads DB_MIGRATOR_PASSWORD and DB_APP_PASSWORD from the environment as scripting variables.
SET NOCOUNT ON;

-- Compose cannot require variables per profile, so an unset password must stop the deploy here.
IF LEN(N'$(DB_MIGRATOR_PASSWORD)') < 12 OR LEN(N'$(DB_APP_PASSWORD)') < 12
    THROW 50000, N'DB_MIGRATOR_PASSWORD and DB_APP_PASSWORD must be set (at least 12 characters).', 1;
GO

IF DB_ID(N'PocketStore') IS NULL
    CREATE DATABASE [PocketStore];
GO

IF SUSER_ID(N'pocketstore_migrator') IS NULL
    CREATE LOGIN [pocketstore_migrator] WITH PASSWORD = N'$(DB_MIGRATOR_PASSWORD)', CHECK_POLICY = ON, DEFAULT_DATABASE = [PocketStore];
ELSE
    ALTER LOGIN [pocketstore_migrator] WITH PASSWORD = N'$(DB_MIGRATOR_PASSWORD)';

IF SUSER_ID(N'pocketstore_app') IS NULL
    CREATE LOGIN [pocketstore_app] WITH PASSWORD = N'$(DB_APP_PASSWORD)', CHECK_POLICY = ON, DEFAULT_DATABASE = [PocketStore];
ELSE
    ALTER LOGIN [pocketstore_app] WITH PASSWORD = N'$(DB_APP_PASSWORD)';
GO

USE [PocketStore];

-- Schema changes only through the migrations bundle.
IF USER_ID(N'pocketstore_migrator') IS NULL
    CREATE USER [pocketstore_migrator] FOR LOGIN [pocketstore_migrator];
ALTER ROLE [db_owner] ADD MEMBER [pocketstore_migrator];

-- The running API only reads and writes data.
IF USER_ID(N'pocketstore_app') IS NULL
    CREATE USER [pocketstore_app] FOR LOGIN [pocketstore_app];
ALTER ROLE [db_datareader] ADD MEMBER [pocketstore_app];
ALTER ROLE [db_datawriter] ADD MEMBER [pocketstore_app];
GO
