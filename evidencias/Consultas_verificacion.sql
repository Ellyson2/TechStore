-- Ejecutar una vez en cada base de demostracion (cambiar USE).
USE TechStoreDB;
GO
SELECT 'Categoria' AS Tabla, COUNT(*) AS Filas FROM Categoria
UNION ALL SELECT 'Producto', COUNT(*) FROM Producto
UNION ALL SELECT 'Cliente', COUNT(*) FROM Cliente
UNION ALL SELECT 'Venta', COUNT(*) FROM Venta
UNION ALL SELECT 'DetalleVenta', COUNT(*) FROM DetalleVenta;
SELECT TOP (5) * FROM Producto ORDER BY IdProducto;
SELECT name, type_desc FROM sys.objects WHERE type IN ('PK','FK','UQ','C','D') AND is_ms_shipped=0 ORDER BY type_desc,name;
-- Ventas con total inconsistente (debe devolver 0 filas):
SELECT v.IdVenta, v.Total, SUM(d.Cantidad*d.PrecioUnitario) AS Calculado
FROM Venta v JOIN DetalleVenta d ON v.IdVenta=d.IdVenta
GROUP BY v.IdVenta,v.Total HAVING v.Total<>SUM(d.Cantidad*d.PrecioUnitario);
