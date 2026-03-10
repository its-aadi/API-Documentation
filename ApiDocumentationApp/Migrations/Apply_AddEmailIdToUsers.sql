-- Apply migration 20260228235800_AddEmailIdToUsers manually
-- Run this against ApiDocumentationDb when only the first 2 migrations are in the database.

-- 1. Add EmailId column to Users
IF NOT EXISTS (
    SELECT 1 FROM sys.columns 
    WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = 'EmailId'
)
BEGIN
    ALTER TABLE [dbo].[Users] ADD [EmailId] nvarchar(256) NULL;
END
GO

-- 2. Create unique filtered index on EmailId
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes 
    WHERE object_id = OBJECT_ID(N'dbo.Users') AND name = N'IX_Users_EmailId'
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX [IX_Users_EmailId] ON [dbo].[Users] ([EmailId] ASC)
    WHERE [EmailId] IS NOT NULL;
END
GO

-- 3. Record migration in __EFMigrationsHistory (so EF considers it applied)
IF NOT EXISTS (
    SELECT 1 FROM [dbo].[__EFMigrationsHistory] 
    WHERE [MigrationId] = N'20260228235800_AddEmailIdToUsers'
)
BEGIN
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260228235800_AddEmailIdToUsers', N'8.0.11');
END
GO
