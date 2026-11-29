-- Ejecutar solo sobre bases de prueba. @volumen es un parametro del programa.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
DELETE FROM DetalleVenta; DELETE FROM Venta; DELETE FROM Producto; DELETE FROM Cliente; DELETE FROM Categoria;
DBCC CHECKIDENT ('DetalleVenta', RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('Venta', RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('Producto', RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('Cliente', RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('Categoria', RESEED, 0) WITH NO_INFOMSGS;
SET IDENTITY_INSERT Categoria ON;
INSERT Categoria(IdCategoria,Nombre) VALUES (1,N'Computadoras'),(2,N'Accesorios'),(3,N'Celulares'),(4,N'Redes'),(5,N'Almacenamiento');
SET IDENTITY_INSERT Categoria OFF;
CREATE TABLE #Numeros(n int PRIMARY KEY);
;WITH D(n) AS (SELECT n FROM (VALUES(0),(1),(2),(3),(4),(5),(6),(7),(8),(9)) x(n))
INSERT #Numeros SELECT TOP (@volumen) 1+a.n+10*b.n+100*c.n+1000*d.n+10000*e.n FROM D a CROSS JOIN D b CROSS JOIN D c CROSS JOIN D d CROSS JOIN D e ORDER BY 1;
SET IDENTITY_INSERT Producto ON;
INSERT Producto(IdProducto,Codigo,Nombre,Precio,Stock,IdCategoria)
SELECT n, CONCAT('P',RIGHT(CONCAT('000000',n),6)), CONCAT(N'Producto ',n), 100+n%10000, 1000, 1+(n-1)%5 FROM #Numeros;
SET IDENTITY_INSERT Producto OFF;
SET IDENTITY_INSERT Cliente ON;
INSERT Cliente(IdCliente,Cedula,Nombre,Email) SELECT n, RIGHT(CONCAT('00000000000',n),11), CONCAT(N'Cliente ',n), CONCAT('cliente',n,'@example.test') FROM #Numeros WHERE n<=100;
SET IDENTITY_INSERT Cliente OFF;
SET IDENTITY_INSERT Venta ON;
INSERT Venta(IdVenta,IdCliente,Fecha,Total) SELECT n,1+(n-1)%100,DATEADD(day,-(n%365),CONVERT(datetime2,'2026-01-01')), (100+n%10000)*2 FROM #Numeros WHERE n<=1000;
SET IDENTITY_INSERT Venta OFF;
SET IDENTITY_INSERT DetalleVenta ON;
INSERT DetalleVenta(IdDetalle,IdVenta,IdProducto,Cantidad,PrecioUnitario) SELECT n,n,n,2,100+n%10000 FROM #Numeros WHERE n<=1000;
SET IDENTITY_INSERT DetalleVenta OFF;
UPDATE Producto SET Stock=Stock-2 WHERE IdProducto<=1000;
DROP TABLE #Numeros;
COMMIT;
