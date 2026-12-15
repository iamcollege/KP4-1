-- SHA-256 в приложении хранится как 64-символьная hex-строка в нижнем регистре.
-- Выполните этот скрипт один раз для существующих пользователей.
-- После миграции старые открытые пароли больше не хранятся в базе.

ALTER TABLE [dbo].[Employees]
	ALTER COLUMN [Password] [nvarchar](64) NOT NULL;
GO

-- Пример миграции известных тестовых паролей:
-- admin / admin123
-- остальные тестовые пользователи / 12345
UPDATE [dbo].[Employees]
SET [Password] = LOWER(CONVERT(varchar(64), HASHBYTES('SHA2_256', CONVERT(varchar(4000), N'admin123')), 2))
WHERE [Login] = N'admin' AND LEN([Password]) <> 64;
GO

UPDATE [dbo].[Employees]
SET [Password] = LOWER(CONVERT(varchar(64), HASHBYTES('SHA2_256', CONVERT(varchar(4000), N'12345')), 2))
WHERE [Login] IN (N'kovaleva', N'volkov', N'sokolova', N'morozov') AND LEN([Password]) <> 64;
GO
