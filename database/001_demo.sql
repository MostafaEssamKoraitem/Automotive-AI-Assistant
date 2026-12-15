-- Run only in a dedicated, empty demo database.
SET XACT_ABORT ON;
IF DB_NAME() <> N'AutomotiveAIAssistantDemo' THROW 50001, 'Incorrect demo database', 1;
BEGIN TRANSACTION;
IF SCHEMA_ID('demo') IS NULL EXEC('CREATE SCHEMA demo');
IF OBJECT_ID('demo.Documents', 'U') IS NULL
    CREATE TABLE demo.Documents (Id bigint IDENTITY PRIMARY KEY, Title nvarchar(120) NOT NULL);
IF NOT EXISTS (SELECT 1 FROM demo.Documents)
    INSERT demo.Documents (Title) VALUES (N'Pickup policy');
COMMIT;
