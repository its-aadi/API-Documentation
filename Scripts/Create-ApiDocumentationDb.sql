-- API Documentation database setup
-- Run with: sqlcmd -S . -E -i Create-ApiDocumentationDb.sql
-- Or open in SQL Server Management Studio and execute (F5).
-- For SQL auth: sqlcmd -S . -U YourUser -P YourPassword -i Create-ApiDocumentationDb.sql

-- 1. Create database (skip if it already exists)
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = N'ApiDocumentationDb')
BEGIN
    CREATE DATABASE ApiDocumentationDb;
END
GO

USE ApiDocumentationDb;
GO

-- 2. Create tables (drop and recreate if you need a clean slate; comment out if DB already has data)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = N'AppConfiguration')
BEGIN
    CREATE TABLE dbo.AppConfiguration (
        Id                      INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        SpecsDirectory          NVARCHAR(256)   NOT NULL DEFAULT N'OpenApiSpecs',
        RefreshOnScalarRequest  BIT             NOT NULL DEFAULT 1,
        ScalarRoute             NVARCHAR(256)   NOT NULL DEFAULT N'/api-docs',
        PageTitle               NVARCHAR(512)   NOT NULL DEFAULT N'API Documentation',
        FaviconPath             NVARCHAR(512)   NULL,
        Theme                   NVARCHAR(64)    NOT NULL DEFAULT N'default',
        Layout                  NVARCHAR(64)    NOT NULL DEFAULT N'modern',
        ForceDarkMode           BIT             NULL,
        HideSearch              BIT             NOT NULL DEFAULT 0,
        ShowOperationId         BIT             NOT NULL DEFAULT 0,
        HideDeveloperTools      BIT             NOT NULL DEFAULT 1,
        ExpandAllTags           BIT             NOT NULL DEFAULT 0,
        SortTagsAlphabetically  BIT             NOT NULL DEFAULT 0,
        SortOperationsByMethod  BIT             NOT NULL DEFAULT 0,
        ProxyUrl                NVARCHAR(1024)  NULL,
        MetaTitle               NVARCHAR(256)   NULL,
        MetaDescription         NVARCHAR(512)   NULL,
        IntroHtml               NVARCHAR(MAX)   NULL,
        HeaderLogoPath          NVARCHAR(512)   NULL,
        CustomToolbarHtml       NVARCHAR(MAX)   NULL
    );
END
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = N'ProjectConfiguration')
BEGIN
    CREATE TABLE dbo.ProjectConfiguration (
        Id            INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name          NVARCHAR(128)     NOT NULL,
        Title         NVARCHAR(256)     NOT NULL,
        OpenApiUrl    NVARCHAR(1024)    NOT NULL,
        Description   NVARCHAR(MAX)     NULL,
        SwaggerUiUrl  NVARCHAR(1024)    NULL,
        DisplayOrder  INT               NOT NULL DEFAULT 0,
        IsActive      BIT               NOT NULL DEFAULT 1
    );

    CREATE UNIQUE INDEX IX_ProjectConfiguration_Name ON dbo.ProjectConfiguration (Name);
END
GO

-- 3. Seed data (only if AppConfiguration is empty)
IF NOT EXISTS (SELECT 1 FROM dbo.AppConfiguration)
BEGIN
    SET IDENTITY_INSERT dbo.AppConfiguration ON;

    INSERT INTO dbo.AppConfiguration (
        Id, SpecsDirectory, RefreshOnScalarRequest, ScalarRoute, PageTitle, FaviconPath,
        Theme, Layout, ForceDarkMode, HideSearch, ShowOperationId, HideDeveloperTools,
        ExpandAllTags, SortTagsAlphabetically, SortOperationsByMethod,
        ProxyUrl, MetaTitle, MetaDescription, IntroHtml, HeaderLogoPath, CustomToolbarHtml
    ) VALUES (
        1,
        N'OpenApiSpecs',
        1,
        N'/api-docs',
        N'Contec Global - API Documentation',
        NULL,
        N'default',
        N'modern',
        NULL,
        0,
        0,
        1,
        0,
        0,
        0,
        NULL,
        NULL,
        NULL,
        NULL,
        N'/logo.png',
        NULL
    );

    SET IDENTITY_INSERT dbo.AppConfiguration OFF;
END
GO

-- Seed project sources (only if ProjectConfiguration is empty)
IF NOT EXISTS (SELECT 1 FROM dbo.ProjectConfiguration)
BEGIN
    INSERT INTO dbo.ProjectConfiguration (Name, Title, OpenApiUrl, Description, SwaggerUiUrl, DisplayOrder, IsActive) VALUES
    (N'LIS_RP', N'Resident Permit - Liberia', N'http://192.168.5.207:1002/swagger/docs/v1', N'APIs for the **Resident Permit** system (Liberia). Use these endpoints to submit and manage permit applications.', N'http://192.168.5.207:1002/swagger', 0, 1),
    (N'SMS', N'School Management System', N'http://192.168.5.209:1008/swagger/v1/swagger.json', N'APIs for the **School Management System**. Covers students, classes, and reporting.', N'http://192.168.5.209:1008/swagger', 1, 1),
    (N'NPF', N'Nigerian Police Force', N'http://192.168.5.206:8081/swagger/v1/swagger.json', N'APIs for the **Nigerian Police Force**. Covers police operations, personnel, and reporting.', N'http://192.168.5.206:8081/swagger/index.html', 2, 1);
END
GO

-- Add IsActive to existing ProjectConfiguration table (safe to run if column already exists)
IF EXISTS (SELECT * FROM sys.tables WHERE name = N'ProjectConfiguration')
   AND NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.ProjectConfiguration') AND name = N'IsActive')
BEGIN
    ALTER TABLE dbo.ProjectConfiguration ADD IsActive BIT NOT NULL DEFAULT 1;
END
GO

PRINT 'ApiDocumentationDb setup complete.';
