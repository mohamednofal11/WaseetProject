SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET XACT_ABORT ON;

IF DB_NAME() IN (N'master', N'model', N'msdb', N'tempdb')
BEGIN
    RAISERROR(N'Run this script inside the Waseet local development database.', 16, 1);
    RETURN;
END;

DECLARE @Tables TABLE (Ord int PRIMARY KEY, Name sysname);
INSERT INTO @Tables (Ord, Name) VALUES
 (1, N'ContactReplies'), (2, N'ContactMessages'), (3, N'Payments'), (4, N'InquiryMessages'), (5, N'Inquiries'),
 (6, N'Notifications'), (7, N'Reports'), (8, N'VerificationRequests'), (9, N'Favorites'), (10, N'PropertyImages'),
 (11, N'PropertyAssignments'), (12, N'Properties'), (13, N'BrokerProfiles'), (14, N'Companies'),
 (15, N'PasswordResetTokens'), (16, N'PhoneVerificationCodes'), (17, N'Users'),
 (18, N'Areas'), (19, N'PropertyTypes'), (20, N'PropertyCategories'), (21, N'Roles');

DECLARE @Counts TABLE (Name sysname PRIMARY KEY, RowsBefore int NULL, RowsAfter int NULL);
DECLARE @Name sysname, @Sql nvarchar(max), @N int;

DECLARE c CURSOR LOCAL FAST_FORWARD FOR SELECT Name FROM @Tables ORDER BY Ord;
OPEN c; FETCH NEXT FROM c INTO @Name;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF OBJECT_ID(N'dbo.' + QUOTENAME(@Name), N'U') IS NOT NULL
    BEGIN
        SET @Sql = N'SELECT @n = COUNT(*) FROM dbo.' + QUOTENAME(@Name);
        EXEC sp_executesql @Sql, N'@n int OUTPUT', @n = @N OUTPUT;
        INSERT INTO @Counts (Name, RowsBefore) VALUES (@Name, @N);
    END;
    FETCH NEXT FROM c INTO @Name;
END;
CLOSE c; DEALLOCATE c;

DECLARE @Keep TABLE (Id int PRIMARY KEY);
INSERT INTO @Keep (Id)
SELECT u.Id FROM dbo.Users u JOIN dbo.Roles r ON r.Id = u.RoleId WHERE LOWER(r.Name) = N'admin';

IF NOT EXISTS (SELECT 1 FROM @Keep)
BEGIN
    RAISERROR(N'No admin account found. Nothing was deleted.', 16, 1);
    RETURN;
END;

SELECT pi.Url AS ImageUrlToDelete FROM dbo.PropertyImages pi;

BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.ContactReplies', N'U') IS NOT NULL EXEC (N'DELETE FROM dbo.ContactReplies;');
IF OBJECT_ID(N'dbo.ContactMessages', N'U') IS NOT NULL EXEC (N'DELETE FROM dbo.ContactMessages;');
DELETE FROM dbo.Payments;
DELETE FROM dbo.InquiryMessages;
DELETE FROM dbo.Inquiries;
DELETE FROM dbo.Notifications;
DELETE FROM dbo.Reports;
IF OBJECT_ID(N'dbo.VerificationRequests', N'U') IS NOT NULL EXEC (N'DELETE FROM dbo.VerificationRequests;');
DELETE FROM dbo.Favorites;
DELETE FROM dbo.PropertyImages;
DELETE FROM dbo.PropertyAssignments;
DELETE FROM dbo.Properties;
DELETE FROM dbo.BrokerProfiles;
DELETE FROM dbo.Companies;
DELETE FROM dbo.PasswordResetTokens;
DELETE FROM dbo.PhoneVerificationCodes;
DELETE FROM dbo.Users WHERE Id NOT IN (SELECT Id FROM @Keep);

DECLARE r CURSOR LOCAL FAST_FORWARD FOR SELECT Name FROM @Tables WHERE Ord <= 17 ORDER BY Ord;
OPEN r; FETCH NEXT FROM r INTO @Name;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF OBJECT_ID(N'dbo.' + QUOTENAME(@Name), N'U') IS NOT NULL
       AND EXISTS (SELECT 1 FROM sys.identity_columns WHERE object_id = OBJECT_ID(N'dbo.' + QUOTENAME(@Name)) AND last_value IS NOT NULL)
    BEGIN
        SET @Sql = N'DECLARE @m int = (SELECT ISNULL(MAX(Id), 0) FROM dbo.' + QUOTENAME(@Name) + N'); DBCC CHECKIDENT (''dbo.' + @Name + N''', RESEED, @m) WITH NO_INFOMSGS;';
        EXEC (@Sql);
    END;
    FETCH NEXT FROM r INTO @Name;
END;
CLOSE r; DEALLOCATE r;

COMMIT TRANSACTION;

DECLARE a CURSOR LOCAL FAST_FORWARD FOR SELECT Name FROM @Counts;
OPEN a; FETCH NEXT FROM a INTO @Name;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @Sql = N'SELECT @n = COUNT(*) FROM dbo.' + QUOTENAME(@Name);
    EXEC sp_executesql @Sql, N'@n int OUTPUT', @n = @N OUTPUT;
    UPDATE @Counts SET RowsAfter = @N WHERE Name = @Name;
    FETCH NEXT FROM a INTO @Name;
END;
CLOSE a; DEALLOCATE a;

SELECT t.Name AS TableName, k.RowsBefore, k.RowsAfter
FROM @Tables t JOIN @Counts k ON k.Name = t.Name
ORDER BY t.Ord;

SELECT u.Id, u.Email, r.Name AS Role FROM dbo.Users u JOIN dbo.Roles r ON r.Id = u.RoleId;
