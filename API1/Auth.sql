SET NOCOUNT ON;
IF COL_LENGTH('dbo.Users', 'is_active') IS NULL
BEGIN
    ALTER TABLE dbo.Users
        ADD is_active BIT NOT NULL CONSTRAINT DF_Users_is_active DEFAULT (1);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE role_name = N'Покупатель')
    INSERT dbo.Roles(role_name) VALUES (N'Покупатель');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE role_name = N'Администратор')
    INSERT dbo.Roles(role_name) VALUES (N'Администратор');
GO
