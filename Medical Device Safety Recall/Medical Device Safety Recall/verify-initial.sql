IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
EXEC sp_rename N'[SharedFindings]', N'Shares', 'OBJECT';

EXEC sp_rename N'[Shares].[IX_SharedFindings_CustomerId]', N'IX_Shares_CustomerId', 'INDEX';

EXEC sp_rename N'[Shares].[IX_SharedFindings_RiskReviewId]', N'IX_Shares_RiskReviewId', 'INDEX';

EXEC sp_rename N'dbo.PK_SharedFindings', N'PK_Shares', N'OBJECT';

EXEC sp_rename N'dbo.FK_SharedFindings_Reviews_RiskReviewId', N'FK_Shares_Reviews_RiskReviewId', N'OBJECT';

EXEC sp_rename N'dbo.FK_SharedFindings_AspNetUsers_CustomerId', N'FK_Shares_AspNetUsers_CustomerId', N'OBJECT';

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261129103753_InitialCreate', N'10.0.0');

COMMIT;
GO

