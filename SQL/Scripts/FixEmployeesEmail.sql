USE [ktotoevent-kp];
GO

IF COL_LENGTH(N'dbo.Employees', N'Email') IS NULL
BEGIN
	ALTER TABLE [dbo].[Employees]
		ADD [Email] [nvarchar](100) NULL;
END
GO
