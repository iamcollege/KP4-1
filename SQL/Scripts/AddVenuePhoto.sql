IF COL_LENGTH('dbo.Venues', 'Photo') IS NULL
BEGIN
	ALTER TABLE [dbo].[Venues]
		ADD [Photo] [varbinary](max) NULL;
END
GO
