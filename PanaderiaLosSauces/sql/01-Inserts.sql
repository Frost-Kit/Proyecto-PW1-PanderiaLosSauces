-- ============================================================
-- DATOS DE PRUEBA - PANADERIA LOS SAUCES
-- PostgreSQL / EF Core - ASP.NET Core MVC .NET 10
--
-- Ejecutar DESPUES de aplicar las migraciones (base vacia).
-- No inserta registros en "Cuentas".
-- Asume tablas vacias con claves primarias autoincrementales
-- para que los IDs generados coincidan con las FK referenciadas.
-- ============================================================

BEGIN;

-- ------------------------------------------------------------
-- 1. CARGOS Y CATEGORIAS
-- ------------------------------------------------------------

INSERT INTO "CargoRoles" ("Nombre", "Descripcion", "Estado")
VALUES
    ('Administrador', 'Administracion general del negocio', 1),
    ('Panadero', 'Elaboracion de panes y masas', 1),
    ('Pastelero', 'Elaboracion de tortas y productos dulces', 1),
    ('Vendedor', 'Atencion al cliente y ventas', 1),
    ('Encargado de almacen', 'Control de insumos y productos', 1);

INSERT INTO "Categorias" ("Nombre", "Descripcion", "Estado")
VALUES
    ('Panes', 'Panes tradicionales y especiales', 1),
    ('Masas y salados', 'Empanadas, cuñapes y productos salados', 1),
    ('Pasteleria', 'Tortas, queques y masas dulces', 1),
    ('Galletas', 'Galletas y masitas', 1),
    ('Bebidas', 'Bebidas para acompañar', 1),
    ('Harinas', 'Harinas y derivados', 1),
    ('Lacteos y grasas', 'Leche, mantequilla y grasas', 1),
    ('Otros insumos', 'Azucar, levadura, huevos y otros', 1);

-- ------------------------------------------------------------
-- 2. PERSONAS (TPH: Persona, Cliente y Personal)
-- Discriminator identifica el tipo concreto.
-- ------------------------------------------------------------

INSERT INTO "Personas"
("Nombre", "ApellidoPat", "ApellidoMat", "DocumentoIdentidad",
 "Telefono", "Direccion", "Estado", "Discriminator", "PersonaId",
 "NotasPedido", "PuntosFidelidad", "Personal_PersonaId", "CargoRolId",
 "Turno", "FechaInicio", "FechaFin")
VALUES
-- Personal
('Maria', 'Rojas', 'Vargas', '6012345', '72910001', 'Barrio Central, Tarija', 1, 'Personal', NULL, NULL, NULL, 1, 1, 'Mañana', '2025-01-10', '2099-12-31'),
('Carlos', 'Mendez', 'Flores', '6023456', '72910002', 'Av. La Paz, Tarija', 1, 'Personal', NULL, NULL, NULL, 2, 2, 'Mañana', '2025-02-01', '2099-12-31'),
('Ana', 'Gutierrez', 'Lopez', '6034567', '72910003', 'Villa Fátima, Tarija', 1, 'Personal', NULL, NULL, NULL, 3, 3, 'Tarde', '2025-02-15', '2099-12-31'),
('Jorge', 'Vargas', 'Camacho', '6045678', '72910004', 'San Roque, Tarija', 1, 'Personal', NULL, NULL, NULL, 4, 4, 'Mañana', '2025-03-01', '2099-12-31'),
('Lucia', 'Paredes', 'Molina', '6056789', '72910005', 'Las Panosas, Tarija', 1, 'Personal', NULL, NULL, NULL, 5, 5, 'Tarde', '2025-03-10', '2099-12-31'),

-- Clientes
('Pedro', 'Alvarez', 'Soto', '7012345', '72920001', 'Centro, Tarija', 1, 'Cliente', 6, 'Prefiere pan integral', 35, NULL, NULL, NULL, NULL, NULL),
('Sofia', 'Mamani', 'Cruz', '7023456', '72920002', 'El Molino, Tarija', 1, 'Cliente', 7, 'Sin observaciones', 12, NULL, NULL, NULL, NULL, NULL),
('Diego', 'Fernandez', 'Ruiz', '7034567', '72920003', 'Morros Blancos, Tarija', 1, 'Cliente', 8, 'Encarga productos los viernes', 58, NULL, NULL, NULL, NULL, NULL),
('Valeria', 'Castro', 'Duran', '7045678', '72920004', 'San Bernardo, Tarija', 1, 'Cliente', 9, 'Prefiere productos sin mucha azucar', 20, NULL, NULL, NULL, NULL, NULL),
('Miguel', 'Arce', 'Vega', '7056789', '72920005', 'Abaroa, Tarija', 1, 'Cliente', 10, 'Sin observaciones', 7, NULL, NULL, NULL, NULL, NULL),
('Camila', 'Torrez', 'Rios', '7067890', '72920006', 'La Pampa, Tarija', 1, 'Cliente', 11, 'Compra para oficina', 42, NULL, NULL, NULL, NULL, NULL),
('Fernando', 'Nava', 'Salinas', '7078901', '72920007', 'Juan XXIII, Tarija', 1, 'Cliente', 12, 'Sin observaciones', 16, NULL, NULL, NULL, NULL, NULL),
('Gabriela', 'Mendoza', 'Vaca', '7089012', '72920008', 'Senac, Tarija', 1, 'Cliente', 13, 'Prefiere cuñapes', 31, NULL, NULL, NULL, NULL, NULL),
('Andres', 'Cabrera', 'Lima', '7090123', '72920009', 'Tabladita, Tarija', 1, 'Cliente', 14, 'Sin observaciones', 4, NULL, NULL, NULL, NULL, NULL),
('Natalia', 'Aguilar', 'Sanchez', '7101234', '72920010', 'El Tejar, Tarija', 1, 'Cliente', 15, 'Encargos ocasionales', 25, NULL, NULL, NULL, NULL, NULL),
('Raul', 'Ortega', 'Rojas', '7112345', '72920011', 'Aeropuerto, Tarija', 1, 'Cliente', 16, 'Sin observaciones', 9, NULL, NULL, NULL, NULL, NULL),
('Paola', 'Flores', 'Cardenas', '7123456', '72920012', 'Miraflores, Tarija', 1, 'Cliente', 17, 'Compra pan integral', 47, NULL, NULL, NULL, NULL, NULL);

-- ------------------------------------------------------------
-- 3. PROVEEDORES
-- ------------------------------------------------------------

INSERT INTO "Proveedores"
("Nombre", "Direccion", "NombreContacto", "TelefonoContacto", "Estado")
VALUES
    ('Distribuidora San Juan', 'Av. Circunvalacion, Tarija', 'Roberto Lima', '72930001', 1),
    ('Molinos del Sur', 'Parque Industrial, Tarija', 'Patricia Rios', '72930002', 1),
    ('Lacteos La Campiña', 'Zona El Portillo, Tarija', 'Hugo Salazar', '72930003', 1),
    ('Granja Los Olivos', 'San Lorenzo, Tarija', 'Elena Cruz', '72930004', 1),
    ('Envases Tarija', 'Av. Integracion, Tarija', 'Mario Vargas', '72930005', 1);

-- ------------------------------------------------------------
-- 4. INSUMOS
-- StockActual se expresa en la unidad indicada.
-- ------------------------------------------------------------

INSERT INTO "Insumos"
("Nombre", "UnidadMedida", "StockActual", "Estado", "CategoriaId")
VALUES
    ('Harina de trigo', 'kg', 180, 1, 6),
    ('Harina integral', 'kg', 45, 1, 6),
    ('Azucar', 'kg', 70, 1, 8),
    ('Levadura fresca', 'kg', 12, 1, 8),
    ('Sal', 'kg', 20, 1, 8),
    ('Mantequilla', 'kg', 28, 1, 7),
    ('Leche', 'l', 55, 1, 7),
    ('Huevos', 'unidad', 240, 1, 8),
    ('Queso', 'kg', 25, 1, 7),
    ('Aceite vegetal', 'l', 30, 1, 8),
    ('Cacao en polvo', 'kg', 8, 1, 8),
    ('Dulce de leche', 'kg', 15, 1, 8),
    ('Polvo de hornear', 'kg', 6, 1, 8),
    ('Esencia de vainilla', 'l', 4, 1, 8),
    ('Bolsas de papel', 'unidad', 500, 1, 8);

-- ------------------------------------------------------------
-- 5. PRODUCTOS
-- ------------------------------------------------------------

INSERT INTO "Productos"
("Nombre", "Descripcion", "PrecioVenta", "StockActual", "Estado", "CategoriaId")
VALUES
    ('Pan frances', 'Pan tradicional de consumo diario', 0.80, 180, 1, 1),
    ('Pan integral', 'Pan elaborado con harina integral', 2.50, 35, 1, 1),
    ('Marraqueta', 'Pan crocante de elaboracion diaria', 1.00, 120, 1, 1),
    ('Cuñape', 'Producto tradicional elaborado con queso', 2.50, 45, 1, 2),
    ('Empanada de queso', 'Empanada horneada rellena de queso', 4.00, 30, 1, 2),
    ('Empanada de pollo', 'Empanada horneada rellena de pollo', 5.00, 25, 1, 2),
    ('Queque de vainilla', 'Porcion de queque sabor vainilla', 5.00, 22, 1, 3),
    ('Torta de chocolate', 'Porcion de torta de chocolate', 12.00, 15, 1, 3),
    ('Torta de cumpleaños', 'Torta entera bajo pedido', 120.00, 3, 1, 3),
    ('Galletas de mantequilla', 'Paquete de galletas artesanales', 8.00, 18, 1, 4),
    ('Galletas de avena', 'Paquete de galletas de avena', 9.00, 14, 1, 4),
    ('Rosquetes', 'Rosquetes tradicionales', 3.00, 40, 1, 4),
    ('Rollito de canela', 'Masa dulce con canela y azucar', 6.00, 20, 1, 3),
    ('Pan de queso', 'Pan suave con queso', 3.50, 28, 1, 1),
    ('Brownie', 'Porcion de brownie de chocolate', 7.00, 16, 1, 3);

-- ------------------------------------------------------------
-- 6. RECETAS Y DETALLES
-- ------------------------------------------------------------

INSERT INTO "Recetas" ("ProductoId", "Indicaciones", "Estado")
VALUES
    (1, 'Amasar, fermentar y hornear', 1),
    (2, 'Amasar y dejar fermentar', 1),
    (4, 'Mezclar, formar y hornear', 1),
    (5, 'Preparar relleno y hornear', 1),
    (7, 'Batir, mezclar y hornear', 1),
    (8, 'Preparar mezcla de chocolate', 1),
    (10, 'Formar galletas y hornear', 1),
    (13, 'Enrollar la masa con canela', 1),
    (14, 'Mezclar masa con queso', 1),
    (15, 'Mezclar cacao y hornear', 1);

INSERT INTO "DetallesReceta" ("RecetaId", "InsumoId", "CantidadRequerida")
VALUES
    (1, 1, 1.00), (1, 4, 0.02), (1, 5, 0.02),
    (2, 2, 0.80), (2, 1, 0.20), (2, 4, 0.02),
    (3, 9, 0.30), (3, 1, 0.20), (3, 8, 1.00),
    (4, 1, 0.40), (4, 9, 0.25), (4, 6, 0.05),
    (5, 1, 0.50), (5, 3, 0.25), (5, 8, 3.00),
    (5, 7, 0.20), (5, 14, 0.01),
    (6, 1, 0.40), (6, 3, 0.30), (6, 11, 0.08),
    (6, 8, 3.00), (6, 6, 0.15),
    (7, 1, 0.30), (7, 3, 0.15), (7, 6, 0.12),
    (7, 8, 2.00), (8, 1, 0.40), (8, 3, 0.15),
    (8, 6, 0.10), (8, 13, 0.01),
    (9, 1, 0.40), (9, 9, 0.20), (9, 8, 2.00),
    (10, 1, 0.30), (10, 11, 0.10), (10, 3, 0.20),
    (10, 6, 0.10), (10, 8, 2.00);

-- ------------------------------------------------------------
-- 7. COMPRAS Y DETALLES DE COMPRA
-- Los totales coinciden con la suma de sus detalles.
-- ------------------------------------------------------------

INSERT INTO "Compras"
("FechaCompra", "Total", "ProveedorId", "UsuarioId", "PersonalId", "Estado")
VALUES
    ('2026-11-20 09:00:00+00', 550.00, 2, NULL, 1, 1),
    ('2026-11-22 10:30:00+00', 450.00, 3, NULL, 5, 1),
    ('2026-11-25 08:45:00+00', 290.00, 4, NULL, 1, 1),
    ('2026-11-28 11:00:00+00', 155.00, 1, NULL, 5, 1),
    ('2026-12-01 09:15:00+00', 465.00, 2, NULL, 1, 1),
    ('2026-12-03 10:00:00+00', 200.00, 3, NULL, 5, 1);

INSERT INTO "DetallesCompra"
("CompraId", "InsumoId", "Cantidad", "CostoUnitario")
VALUES
    (1, 1, 100.00, 3.50), (1, 2, 20.00, 4.00), (1, 3, 20.00, 4.50), (1, 5, 20.00, 1.50),
    (2, 6, 20.00, 12.00), (2, 7, 20.00, 5.00), (2, 9, 10.00, 11.00),
    (3, 8, 100.00, 1.80), (3, 10, 20.00, 5.00), (3, 14, 2.00, 5.00),
    (4, 4, 10.00, 8.00), (4, 13, 5.00, 7.00), (4, 15, 100.00, 0.40),
    (5, 1, 80.00, 3.50), (5, 3, 30.00, 4.50), (5, 11, 5.00, 10.00),
    (6, 12, 10.00, 9.00), (6, 6, 5.00, 12.00), (6, 7, 10.00, 5.00);

-- ------------------------------------------------------------
-- 8. LOTES Y RELACION CON INSUMOS / PRODUCTOS
-- ------------------------------------------------------------

INSERT INTO "Lotes"
("CodigoLote", "TipoLote", "FechaProduccion", "FechaVencimiento",
 "CantidadInicial", "CantidadActual", "CostoUnitario", "Estado")
VALUES
    ('INS-20261120-01', 'Insumo', '2026-11-20 00:00:00+00', '2027-05-20 00:00:00+00', 100, 75, 3.50, 1),
    ('INS-20261120-02', 'Insumo', '2026-11-20 00:00:00+00', '2027-05-20 00:00:00+00', 20, 15, 4.00, 1),
    ('INS-20261122-01', 'Insumo', '2026-11-22 00:00:00+00', '2026-12-22 00:00:00+00', 20, 12, 12.00, 1),
    ('INS-20261125-01', 'Insumo', '2026-11-25 00:00:00+00', '2026-12-25 00:00:00+00', 100, 60, 1.80, 1),
    ('INS-20261128-01', 'Insumo', '2026-11-28 00:00:00+00', '2027-11-28 00:00:00+00', 10, 7, 8.00, 1),
    ('PRO-20261201-01', 'Producto', '2026-12-01 05:00:00+00', '2026-12-02 05:00:00+00', 250, 180, 0.45, 1),
    ('PRO-20261202-01', 'Producto', '2026-12-02 05:00:00+00', '2026-12-03 05:00:00+00', 100, 70, 0.60, 1),
    ('PRO-20261203-01', 'Producto', '2026-12-03 05:00:00+00', '2026-12-05 05:00:00+00', 60, 42, 1.20, 1),
    ('PRO-20261204-01', 'Producto', '2026-12-04 05:00:00+00', '2026-12-06 05:00:00+00', 40, 25, 2.10, 1),
    ('PRO-20261205-01', 'Producto', '2026-12-05 05:00:00+00', '2026-12-07 05:00:00+00', 30, 18, 3.00, 1);

INSERT INTO "LotesInsumo" ("InsumoId", "DetalleCompraId")
VALUES
    (1, 1), (2, 2), (6, 5), (8, 8), (4, 11),
    (1, 14), (12, 17);

INSERT INTO "LotesProducto" ("ProductoId")
VALUES
    (1), (3), (4), (5), (7),
    (8), (10), (13), (14), (15);

-- ------------------------------------------------------------
-- 9. VENTAS Y DETALLES DE VENTA
-- ------------------------------------------------------------

INSERT INTO "Ventas"
("FechaVenta", "Total", "ClienteId", "PersonalId", "UsuarioId", "Estado")
VALUES
    ('2026-12-01 13:15:00+00', 16.00, 6, 4, NULL, 1),
    ('2026-12-01 16:40:00+00', 25.00, 7, 4, NULL, 1),
    ('2026-12-02 12:05:00+00', 32.00, 8, 1, NULL, 1),
    ('2026-12-02 17:20:00+00', 18.00, 9, 4, NULL, 1),
    ('2026-12-03 11:30:00+00', 120.00, 10, 1, NULL, 1),
    ('2026-12-03 15:10:00+00', 21.00, 11, 4, NULL, 1),
    ('2026-12-04 10:45:00+00', 24.00, 12, 1, NULL, 1),
    ('2026-12-04 18:00:00+00', 30.00, 13, 4, NULL, 1),
    ('2026-12-05 12:25:00+00', 36.00, 14, 1, NULL, 1),
    ('2026-12-05 16:55:00+00', 22.00, 15, 4, NULL, 1),
    ('2026-12-06 11:05:00+00', 18.00, 16, 1, NULL, 1),
    ('2026-12-06 14:35:00+00', 27.00, 17, 4, NULL, 1);

INSERT INTO "DetallesVenta"
("VentaId", "ProductoId", "LoteProductoId", "Cantidad", "PrecioUnitario", "Subtotal")
VALUES
    (1, 1, 1, 10, 0.80, 8.00), (1, 4, 3, 2, 2.50, 5.00), (1, 12, 7, 1, 3.00, 3.00),
    (2, 5, 4, 3, 4.00, 12.00), (2, 7, 5, 2, 5.00, 10.00), (2, 1, 1, 3, 1.00, 3.00),
    (3, 8, 6, 2, 12.00, 24.00), (3, 1, 1, 10, 0.80, 8.00),
    (4, 10, 7, 1, 8.00, 8.00), (4, 13, 8, 1, 6.00, 6.00), (4, 1, 1, 5, 0.80, 4.00),
    (5, 9, 6, 1, 120.00, 120.00),
    (6, 14, 9, 3, 3.50, 10.50), (6, 4, 3, 3, 2.50, 7.50), (6, 1, 1, 3, 1.00, 3.00),
    (7, 11, 7, 2, 9.00, 18.00), (7, 12, 7, 2, 3.00, 6.00),
    (8, 6, 4, 2, 5.00, 10.00), (8, 5, 4, 3, 4.00, 12.00), (8, 1, 1, 10, 0.80, 8.00),
    (9, 15, 10, 3, 7.00, 21.00), (9, 8, 6, 1, 12.00, 12.00), (9, 1, 1, 3, 1.00, 3.00),
    (10, 7, 5, 2, 5.00, 10.00), (10, 4, 3, 2, 2.50, 5.00), (10, 1, 1, 7, 1.00, 7.00),
    (11, 2, 2, 4, 2.50, 10.00), (11, 3, 2, 5, 1.00, 5.00), (11, 12, 7, 1, 3.00, 3.00),
    (12, 13, 8, 2, 6.00, 12.00), (12, 14, 9, 2, 3.50, 7.00), (12, 1, 1, 10, 0.80, 8.00);

COMMIT;

-- NOTAS:
-- 1. Este script esta pensado para una base recien migrada y vacia.
-- 2. No inserta Cuentas ni requiere autenticacion.
-- 3. Los importes son datos ficticios de demostracion, expresados en Bs.
-- 4. Las ventas y compras contienen fechas de ejemplo de noviembre/diciembre de 2026.