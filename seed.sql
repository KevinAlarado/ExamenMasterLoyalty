USE MasterLoyalty;
GO

INSERT INTO dbo.Clientes (Nombre, Apellidos, Direccion, Email, PasswordHash, Rol)
VALUES
    ('Admin',  'MasterLoyalty',  'Corporativo', 'admin@Admin', '$2a$11$ES9Wlq9hPNywhXACa6KhFeyhZN4bArvBAKpeKXcnky4ChAn0JPxOO', 'Admin'),
    ('cliente',  'MasterLoyalty',  'Corporativo', 'cliente@cliente', '$2a$11$NxhOJp5x6REvqT4C01QkJ.v/C9dHnQUYqEcv3Lw93EJqTPDMIgtse', 'Cliente');
GO

INSERT INTO dbo.Tienda (Sucursal, Direccion) VALUES
    ('Sucursal Centro',   'Av. Juárez 45, CDMX'),
    ('Sucursal Norte',    'Blvd. Norte 1200, Monterrey'),
    ('Sucursal Sur',      'Calz. de Tlalpan 800, CDMX');
GO

INSERT INTO dbo.Articulos (Codigo, Descripcion, Precio, Imagen, Stock) VALUES
    ('ART-001', 'Laptop 14" 16GB/512SSD',        14999.00, null,   25),
    ('ART-002', 'Mouse inalámbrico 2.4GHz',         299.90, null,   200),
    ('ART-003', 'Teclado mecánico RGB',            899.50, null,  80),
    ('ART-004', 'Monitor 24" Full HD',            3499.00, null,  40),
    ('ART-005', 'Audífonos Bluetooth',              649.00, null,120);
GO

INSERT INTO dbo.ArticuloTienda (ArticuloId, TiendaId, Stock, Precio)
SELECT a.ArticuloId, t.TiendaId,
       CASE WHEN t.TiendaId = 1 THEN 10 WHEN t.TiendaId = 2 THEN 8 ELSE 7 END,
       a.Precio
FROM dbo.Articulos a
CROSS JOIN dbo.Tienda t
WHERE a.Codigo IN ('ART-001','ART-002');
GO