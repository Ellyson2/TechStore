USE TechStoreDB;
GO
IF COL_LENGTH('dbo.Producto','Marca') IS NULL ALTER TABLE dbo.Producto ADD Marca nvarchar(100) NULL;
GO
-- Si ya existe la base de pruebas, actualizarla tambien.
IF DB_ID('TechStoreDB_Bench') IS NOT NULL
    EXEC(N'USE TechStoreDB_Bench; IF COL_LENGTH(''dbo.Producto'',''Marca'') IS NULL ALTER TABLE dbo.Producto ADD Marca nvarchar(100) NULL;');
GO
