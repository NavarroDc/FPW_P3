/*
    Proyecto 3 - Sistema Web para Carnicería
    Microsoft SQL Server 2022 Express Edition

    Este script:
    1. Crea la base de datos CarniceriaDb desde cero.
    2. Crea catálogos, tablas, PK, FK, restricciones e índices.
    3. Crea la secuencia utilizada para números de factura.
    4. Inserta los datos mínimos de prueba solicitados:
       - 2 clientes
       - 2 personas empleadas
       - 2 proveedores
       - 5 productos
       - 2 facturas, cada una con al menos 2 líneas de detalle

    No depende de rutas físicas, usuarios ni contraseñas del equipo.
*/

USE master;
GO

IF DB_ID(N'CarniceriaDb') IS NOT NULL
BEGIN
    ALTER DATABASE CarniceriaDb
        SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CarniceriaDb;
END;
GO

CREATE DATABASE CarniceriaDb;
GO

USE CarniceriaDb;
GO

/* =========================================================
   CATÁLOGOS
   Los identificadores coinciden con las enumeraciones C#.
   ========================================================= */

CREATE TABLE dbo.TiposIdentificacionPersona
(
    Id TINYINT NOT NULL,
    Nombre NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_TiposIdentificacionPersona PRIMARY KEY (Id),
    CONSTRAINT UQ_TiposIdentificacionPersona_Nombre UNIQUE (Nombre)
);

CREATE TABLE dbo.TiposIdentificacionProveedor
(
    Id TINYINT NOT NULL,
    Nombre NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_TiposIdentificacionProveedor PRIMARY KEY (Id),
    CONSTRAINT UQ_TiposIdentificacionProveedor_Nombre UNIQUE (Nombre)
);

CREATE TABLE dbo.AreasTrabajo
(
    Id TINYINT NOT NULL,
    Nombre NVARCHAR(80) NOT NULL,
    CONSTRAINT PK_AreasTrabajo PRIMARY KEY (Id),
    CONSTRAINT UQ_AreasTrabajo_Nombre UNIQUE (Nombre)
);

CREATE TABLE dbo.Puestos
(
    Id SMALLINT NOT NULL,
    AreaTrabajoId TINYINT NOT NULL,
    Nombre NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_Puestos PRIMARY KEY (Id),
    CONSTRAINT UQ_Puestos_Nombre UNIQUE (Nombre),
    CONSTRAINT UQ_Puestos_IdArea UNIQUE (Id, AreaTrabajoId),
    CONSTRAINT FK_Puestos_AreasTrabajo
        FOREIGN KEY (AreaTrabajoId)
        REFERENCES dbo.AreasTrabajo(Id)
);

CREATE TABLE dbo.TurnosTrabajo
(
    Id TINYINT NOT NULL,
    Nombre NVARCHAR(40) NOT NULL,
    CONSTRAINT PK_TurnosTrabajo PRIMARY KEY (Id),
    CONSTRAINT UQ_TurnosTrabajo_Nombre UNIQUE (Nombre)
);

CREATE TABLE dbo.CategoriasProducto
(
    Id TINYINT NOT NULL,
    Nombre NVARCHAR(80) NOT NULL,
    CONSTRAINT PK_CategoriasProducto PRIMARY KEY (Id),
    CONSTRAINT UQ_CategoriasProducto_Nombre UNIQUE (Nombre)
);

CREATE TABLE dbo.UnidadesMedida
(
    Id TINYINT NOT NULL,
    Nombre NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_UnidadesMedida PRIMARY KEY (Id),
    CONSTRAINT UQ_UnidadesMedida_Nombre UNIQUE (Nombre)
);

CREATE TABLE dbo.TiposSuministro
(
    Id TINYINT NOT NULL,
    Nombre NVARCHAR(80) NOT NULL,
    CONSTRAINT PK_TiposSuministro PRIMARY KEY (Id),
    CONSTRAINT UQ_TiposSuministro_Nombre UNIQUE (Nombre)
);

CREATE TABLE dbo.FrecuenciasEntrega
(
    Id TINYINT NOT NULL,
    Nombre NVARCHAR(80) NOT NULL,
    CONSTRAINT PK_FrecuenciasEntrega PRIMARY KEY (Id),
    CONSTRAINT UQ_FrecuenciasEntrega_Nombre UNIQUE (Nombre)
);

CREATE TABLE dbo.MetodosPago
(
    Id TINYINT NOT NULL,
    Nombre NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_MetodosPago PRIMARY KEY (Id),
    CONSTRAINT UQ_MetodosPago_Nombre UNIQUE (Nombre)
);

CREATE TABLE dbo.EstadosFactura
(
    Id TINYINT NOT NULL,
    Nombre NVARCHAR(30) NOT NULL,
    CONSTRAINT PK_EstadosFactura PRIMARY KEY (Id),
    CONSTRAINT UQ_EstadosFactura_Nombre UNIQUE (Nombre)
);
GO

INSERT INTO dbo.TiposIdentificacionPersona (Id, Nombre)
VALUES
    (1, N'Cédula nacional'),
    (2, N'DIMEX'),
    (3, N'Pasaporte');

INSERT INTO dbo.TiposIdentificacionProveedor (Id, Nombre)
VALUES
    (1, N'Cédula nacional'),
    (2, N'Cédula jurídica'),
    (3, N'DIMEX');

INSERT INTO dbo.AreasTrabajo (Id, Nombre)
VALUES
    (1, N'Administración'),
    (2, N'Ventas y Caja'),
    (3, N'Corte y Preparación'),
    (4, N'Bodega e Inventario'),
    (5, N'Distribución'),
    (6, N'Limpieza');

INSERT INTO dbo.Puestos (Id, AreaTrabajoId, Nombre)
VALUES
    (1, 1, N'Administrador'),
    (2, 1, N'Asistente administrativo'),
    (3, 2, N'Cajero'),
    (4, 2, N'Vendedor'),
    (5, 2, N'Servicio al cliente'),
    (6, 3, N'Carnicero'),
    (7, 3, N'Despostador'),
    (8, 3, N'Empacador'),
    (9, 4, N'Bodeguero'),
    (10, 4, N'Auxiliar de inventario'),
    (11, 5, N'Conductor'),
    (12, 5, N'Ayudante de distribución'),
    (13, 6, N'Personal de limpieza');

INSERT INTO dbo.TurnosTrabajo (Id, Nombre)
VALUES
    (1, N'Mañana'),
    (2, N'Tarde'),
    (3, N'Mixto');

INSERT INTO dbo.CategoriasProducto (Id, Nombre)
VALUES
    (1, N'Carne de Res'),
    (2, N'Carne de Cerdo'),
    (3, N'Pollo'),
    (4, N'Embutidos'),
    (5, N'Productos Procesados'),
    (6, N'Congelados'),
    (7, N'Otros');

INSERT INTO dbo.UnidadesMedida (Id, Nombre)
VALUES
    (1, N'Kilogramo'),
    (2, N'Libra'),
    (3, N'Unidad'),
    (4, N'Paquete'),
    (5, N'Bandeja');

INSERT INTO dbo.TiposSuministro (Id, Nombre)
VALUES
    (1, N'Carne de Res'),
    (2, N'Carne de Cerdo'),
    (3, N'Pollo'),
    (4, N'Embutidos'),
    (5, N'Productos Procesados'),
    (6, N'Empaques'),
    (7, N'Condimentos'),
    (8, N'Otros');

INSERT INTO dbo.FrecuenciasEntrega (Id, Nombre)
VALUES
    (1, N'Diaria'),
    (2, N'Dos veces por semana'),
    (3, N'Semanal'),
    (4, N'Quincenal'),
    (5, N'Contra pedido');

INSERT INTO dbo.MetodosPago (Id, Nombre)
VALUES
    (1, N'Efectivo'),
    (2, N'Tarjeta'),
    (3, N'SINPE Móvil'),
    (4, N'Transferencia');

INSERT INTO dbo.EstadosFactura (Id, Nombre)
VALUES
    (1, N'Pendiente'),
    (2, N'Pagada'),
    (3, N'Anulada');
GO

/* =========================================================
   ENTIDADES PRINCIPALES
   ========================================================= */

CREATE TABLE dbo.Clientes
(
    Id UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT DF_Clientes_Id DEFAULT NEWID(),
    TipoIdentificacionId TINYINT NOT NULL,
    Identificacion NVARCHAR(50) NOT NULL,
    Nombre NVARCHAR(50) NOT NULL,
    PrimerApellido NVARCHAR(75) NOT NULL,
    SegundoApellido NVARCHAR(75) NOT NULL,
    FechaNacimiento DATE NOT NULL,

    CONSTRAINT PK_Clientes PRIMARY KEY (Id),
    CONSTRAINT UQ_Clientes_Identificacion UNIQUE (Identificacion),
    CONSTRAINT FK_Clientes_TipoIdentificacion
        FOREIGN KEY (TipoIdentificacionId)
        REFERENCES dbo.TiposIdentificacionPersona(Id),
    CONSTRAINT CK_Clientes_Identificacion
        CHECK (LEN(LTRIM(RTRIM(Identificacion))) BETWEEN 1 AND 50),
    CONSTRAINT CK_Clientes_Nombre
        CHECK (LEN(LTRIM(RTRIM(Nombre))) BETWEEN 3 AND 50),
    CONSTRAINT CK_Clientes_PrimerApellido
        CHECK (LEN(LTRIM(RTRIM(PrimerApellido))) BETWEEN 3 AND 75),
    CONSTRAINT CK_Clientes_SegundoApellido
        CHECK (LEN(LTRIM(RTRIM(SegundoApellido))) BETWEEN 3 AND 75)
);

CREATE TABLE dbo.Empleados
(
    Id UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT DF_Empleados_Id DEFAULT NEWID(),
    TipoIdentificacionId TINYINT NOT NULL,
    Identificacion NVARCHAR(50) NOT NULL,
    Nombre NVARCHAR(50) NOT NULL,
    PrimerApellido NVARCHAR(75) NOT NULL,
    SegundoApellido NVARCHAR(75) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    SalarioMensual DECIMAL(18,2) NOT NULL,
    FechaIngreso DATE NOT NULL,
    AreaTrabajoId TINYINT NOT NULL,
    PuestoId SMALLINT NOT NULL,
    TurnoId TINYINT NOT NULL,

    CONSTRAINT PK_Empleados PRIMARY KEY (Id),
    CONSTRAINT UQ_Empleados_Identificacion UNIQUE (Identificacion),
    CONSTRAINT FK_Empleados_TipoIdentificacion
        FOREIGN KEY (TipoIdentificacionId)
        REFERENCES dbo.TiposIdentificacionPersona(Id),
    CONSTRAINT FK_Empleados_AreaTrabajo
        FOREIGN KEY (AreaTrabajoId)
        REFERENCES dbo.AreasTrabajo(Id),
    CONSTRAINT FK_Empleados_PuestoArea
        FOREIGN KEY (PuestoId, AreaTrabajoId)
        REFERENCES dbo.Puestos(Id, AreaTrabajoId),
    CONSTRAINT FK_Empleados_Turno
        FOREIGN KEY (TurnoId)
        REFERENCES dbo.TurnosTrabajo(Id),
    CONSTRAINT CK_Empleados_TipoIdentificacion
        CHECK (TipoIdentificacionId IN (1, 2)),
    CONSTRAINT CK_Empleados_Salario
        CHECK (SalarioMensual >= 0 AND SalarioMensual <= 5000000),
    CONSTRAINT CK_Empleados_Identificacion
        CHECK (LEN(LTRIM(RTRIM(Identificacion))) BETWEEN 1 AND 50)
);

CREATE TABLE dbo.Proveedores
(
    Id UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT DF_Proveedores_Id DEFAULT NEWID(),
    TipoIdentificacionId TINYINT NOT NULL,
    Identificacion NVARCHAR(20) NOT NULL,
    RazonSocial NVARCHAR(100) NOT NULL,
    NombreContacto NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(8) NOT NULL,
    CorreoElectronico NVARCHAR(150) NOT NULL,
    TipoSuministroId TINYINT NOT NULL,
    FrecuenciaEntregaId TINYINT NOT NULL,

    CONSTRAINT PK_Proveedores PRIMARY KEY (Id),
    CONSTRAINT UQ_Proveedores_Identificacion UNIQUE (Identificacion),
    CONSTRAINT FK_Proveedores_TipoIdentificacion
        FOREIGN KEY (TipoIdentificacionId)
        REFERENCES dbo.TiposIdentificacionProveedor(Id),
    CONSTRAINT FK_Proveedores_TipoSuministro
        FOREIGN KEY (TipoSuministroId)
        REFERENCES dbo.TiposSuministro(Id),
    CONSTRAINT FK_Proveedores_FrecuenciaEntrega
        FOREIGN KEY (FrecuenciaEntregaId)
        REFERENCES dbo.FrecuenciasEntrega(Id),
    CONSTRAINT CK_Proveedores_RazonSocial
        CHECK (LEN(LTRIM(RTRIM(RazonSocial))) BETWEEN 3 AND 100),
    CONSTRAINT CK_Proveedores_NombreContacto
        CHECK (LEN(LTRIM(RTRIM(NombreContacto))) BETWEEN 3 AND 100),
    CONSTRAINT CK_Proveedores_Telefono
        CHECK (
            LEN(Telefono) = 8
            AND Telefono NOT LIKE '%[^0-9]%'
        ),
    CONSTRAINT CK_Proveedores_Correo
        CHECK (CorreoElectronico LIKE '%_@_%._%')
);

CREATE TABLE dbo.Productos
(
    Id UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT DF_Productos_Id DEFAULT NEWID(),
    Codigo NVARCHAR(20) NOT NULL,
    Nombre NVARCHAR(80) NOT NULL,
    CategoriaId TINYINT NOT NULL,
    UnidadMedidaId TINYINT NOT NULL,
    PrecioPorUnidadMedida DECIMAL(18,2) NOT NULL,
    ExistenciaActual DECIMAL(18,3) NOT NULL,
    ExistenciaMinima DECIMAL(18,3) NOT NULL,
    ProveedorPrincipalId UNIQUEIDENTIFIER NOT NULL,

    CONSTRAINT PK_Productos PRIMARY KEY (Id),
    CONSTRAINT UQ_Productos_Codigo UNIQUE (Codigo),
    CONSTRAINT FK_Productos_Categoria
        FOREIGN KEY (CategoriaId)
        REFERENCES dbo.CategoriasProducto(Id),
    CONSTRAINT FK_Productos_UnidadMedida
        FOREIGN KEY (UnidadMedidaId)
        REFERENCES dbo.UnidadesMedida(Id),
    CONSTRAINT FK_Productos_ProveedorPrincipal
        FOREIGN KEY (ProveedorPrincipalId)
        REFERENCES dbo.Proveedores(Id),
    CONSTRAINT CK_Productos_Codigo
        CHECK (LEN(LTRIM(RTRIM(Codigo))) BETWEEN 1 AND 20),
    CONSTRAINT CK_Productos_Nombre
        CHECK (LEN(LTRIM(RTRIM(Nombre))) BETWEEN 3 AND 80),
    CONSTRAINT CK_Productos_Precio
        CHECK (PrecioPorUnidadMedida > 0),
    CONSTRAINT CK_Productos_ExistenciaActual
        CHECK (ExistenciaActual >= 0),
    CONSTRAINT CK_Productos_ExistenciaMinima
        CHECK (ExistenciaMinima >= 0)
);
GO

/* =========================================================
   FACTURACIÓN MAESTRO-DETALLE
   ========================================================= */

CREATE SEQUENCE dbo.SecuenciaNumeroFactura
    AS BIGINT
    START WITH 3
    INCREMENT BY 1
    MINVALUE 1
    NO CYCLE;
GO

CREATE TABLE dbo.Facturas
(
    Id UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT DF_Facturas_Id DEFAULT NEWID(),
    NumeroFactura NVARCHAR(20) NOT NULL,
    FechaHoraEmision DATETIME2(0) NOT NULL
        CONSTRAINT DF_Facturas_Fecha DEFAULT SYSDATETIME(),
    ClienteId UNIQUEIDENTIFIER NOT NULL,
    EmpleadoId UNIQUEIDENTIFIER NOT NULL,
    MetodoPagoId TINYINT NOT NULL,
    PorcentajeDescuento DECIMAL(5,2) NOT NULL
        CONSTRAINT DF_Facturas_Descuento DEFAULT 0,
    EstadoId TINYINT NOT NULL
        CONSTRAINT DF_Facturas_Estado DEFAULT 1,
    Subtotal DECIMAL(18,2) NOT NULL,
    MontoDescuento DECIMAL(18,2) NOT NULL,
    BaseGravable DECIMAL(18,2) NOT NULL,
    Iva DECIMAL(18,2) NOT NULL,
    Total DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_Facturas PRIMARY KEY (Id),
    CONSTRAINT UQ_Facturas_Numero UNIQUE (NumeroFactura),
    CONSTRAINT FK_Facturas_Cliente
        FOREIGN KEY (ClienteId)
        REFERENCES dbo.Clientes(Id),
    CONSTRAINT FK_Facturas_Empleado
        FOREIGN KEY (EmpleadoId)
        REFERENCES dbo.Empleados(Id),
    CONSTRAINT FK_Facturas_MetodoPago
        FOREIGN KEY (MetodoPagoId)
        REFERENCES dbo.MetodosPago(Id),
    CONSTRAINT FK_Facturas_Estado
        FOREIGN KEY (EstadoId)
        REFERENCES dbo.EstadosFactura(Id),
    CONSTRAINT CK_Facturas_Descuento
        CHECK (PorcentajeDescuento BETWEEN 0 AND 25),
    CONSTRAINT CK_Facturas_Subtotal CHECK (Subtotal >= 0),
    CONSTRAINT CK_Facturas_MontoDescuento CHECK (MontoDescuento >= 0),
    CONSTRAINT CK_Facturas_BaseGravable CHECK (BaseGravable >= 0),
    CONSTRAINT CK_Facturas_Iva CHECK (Iva >= 0),
    CONSTRAINT CK_Facturas_Total CHECK (Total >= 0)
);

CREATE TABLE dbo.DetallesFactura
(
    Id UNIQUEIDENTIFIER NOT NULL
        CONSTRAINT DF_DetallesFactura_Id DEFAULT NEWID(),
    FacturaId UNIQUEIDENTIFIER NOT NULL,
    OrdenLinea INT NOT NULL,
    ProductoId UNIQUEIDENTIFIER NOT NULL,
    UnidadMedidaId TINYINT NOT NULL,
    Cantidad DECIMAL(18,3) NOT NULL,
    PrecioUnitario DECIMAL(18,2) NOT NULL,
    SubtotalLinea DECIMAL(18,2) NOT NULL,

    CONSTRAINT PK_DetallesFactura PRIMARY KEY (Id),
    CONSTRAINT UQ_DetallesFactura_Orden
        UNIQUE (FacturaId, OrdenLinea),
    CONSTRAINT FK_DetallesFactura_Factura
        FOREIGN KEY (FacturaId)
        REFERENCES dbo.Facturas(Id),
    CONSTRAINT FK_DetallesFactura_Producto
        FOREIGN KEY (ProductoId)
        REFERENCES dbo.Productos(Id),
    CONSTRAINT FK_DetallesFactura_UnidadMedida
        FOREIGN KEY (UnidadMedidaId)
        REFERENCES dbo.UnidadesMedida(Id),
    CONSTRAINT CK_DetallesFactura_Orden CHECK (OrdenLinea > 0),
    CONSTRAINT CK_DetallesFactura_Cantidad CHECK (Cantidad > 0),
    CONSTRAINT CK_DetallesFactura_Precio CHECK (PrecioUnitario > 0),
    CONSTRAINT CK_DetallesFactura_Subtotal CHECK (SubtotalLinea >= 0)
);
GO

/* Índices de apoyo para búsquedas, relaciones y reporte semanal. */
CREATE INDEX IX_Clientes_Apellidos
    ON dbo.Clientes (PrimerApellido, SegundoApellido, Nombre);

CREATE INDEX IX_Empleados_Apellidos
    ON dbo.Empleados (PrimerApellido, SegundoApellido, Nombre);

CREATE INDEX IX_Proveedores_RazonSocial
    ON dbo.Proveedores (RazonSocial);

CREATE INDEX IX_Productos_Nombre
    ON dbo.Productos (Nombre);

CREATE INDEX IX_Productos_ProveedorPrincipal
    ON dbo.Productos (ProveedorPrincipalId);

CREATE INDEX IX_Facturas_Cliente
    ON dbo.Facturas (ClienteId);

CREATE INDEX IX_Facturas_Empleado
    ON dbo.Facturas (EmpleadoId);

CREATE INDEX IX_Facturas_EstadoFechaTotal
    ON dbo.Facturas (EstadoId, FechaHoraEmision)
    INCLUDE (NumeroFactura, Subtotal, MontoDescuento, Iva, Total);

CREATE INDEX IX_DetallesFactura_Factura
    ON dbo.DetallesFactura (FacturaId);

CREATE INDEX IX_DetallesFactura_Producto
    ON dbo.DetallesFactura (ProductoId);
GO

/* =========================================================
   DATOS MÍNIMOS DE PRUEBA
   ========================================================= */

DECLARE @Cliente1 UNIQUEIDENTIFIER =
    '11111111-1111-1111-1111-111111111111';
DECLARE @Cliente2 UNIQUEIDENTIFIER =
    '22222222-2222-2222-2222-222222222222';

DECLARE @Empleado1 UNIQUEIDENTIFIER =
    '33333333-3333-3333-3333-333333333333';
DECLARE @Empleado2 UNIQUEIDENTIFIER =
    '44444444-4444-4444-4444-444444444444';

DECLARE @Proveedor1 UNIQUEIDENTIFIER =
    '55555555-5555-5555-5555-555555555555';
DECLARE @Proveedor2 UNIQUEIDENTIFIER =
    '66666666-6666-6666-6666-666666666666';

DECLARE @Producto1 UNIQUEIDENTIFIER =
    '70000000-0000-0000-0000-000000000001';
DECLARE @Producto2 UNIQUEIDENTIFIER =
    '70000000-0000-0000-0000-000000000002';
DECLARE @Producto3 UNIQUEIDENTIFIER =
    '70000000-0000-0000-0000-000000000003';
DECLARE @Producto4 UNIQUEIDENTIFIER =
    '70000000-0000-0000-0000-000000000004';
DECLARE @Producto5 UNIQUEIDENTIFIER =
    '70000000-0000-0000-0000-000000000005';

DECLARE @Factura1 UNIQUEIDENTIFIER =
    '80000000-0000-0000-0000-000000000001';
DECLARE @Factura2 UNIQUEIDENTIFIER =
    '80000000-0000-0000-0000-000000000002';

/* Clientes */
INSERT INTO dbo.Clientes
    (Id, TipoIdentificacionId, Identificacion, Nombre,
     PrimerApellido, SegundoApellido, FechaNacimiento)
VALUES
    (@Cliente1, 1, N'1-1111-1111', N'Andrea',
     N'Rodríguez', N'Vargas', '1990-05-12'),
    (@Cliente2, 1, N'2-2222-2222', N'Marcos',
     N'Gómez', N'Campos', '1985-09-23');

/* Personas empleadas */
INSERT INTO dbo.Empleados
    (Id, TipoIdentificacionId, Identificacion, Nombre,
     PrimerApellido, SegundoApellido, FechaNacimiento,
     SalarioMensual, FechaIngreso, AreaTrabajoId, PuestoId, TurnoId)
VALUES
    (@Empleado1, 1, N'3-3333-3333', N'Laura',
     N'Jiménez', N'Salazar', '1994-02-15',
     575000.00, '2024-01-10', 2, 3, 1),
    (@Empleado2, 1, N'4-4444-4444', N'Daniel',
     N'Chaves', N'Ruiz', '1988-11-08',
     625000.00, '2023-06-01', 3, 6, 2);

/* Proveedores */
INSERT INTO dbo.Proveedores
    (Id, TipoIdentificacionId, Identificacion, RazonSocial,
     NombreContacto, Telefono, CorreoElectronico,
     TipoSuministroId, FrecuenciaEntregaId)
VALUES
    (@Proveedor1, 2, N'3-101-123456',
     N'Carnes del Norte S.A.',
     N'Carlos Méndez', N'88887777',
     N'ventas@carnesnorte.cr', 1, 3),
    (@Proveedor2, 2, N'3-102-654321',
     N'Distribuidora Avícola del Pacífico S.A.',
     N'Paola Rojas', N'87776666',
     N'pedidos@avicolapacifico.cr', 3, 2);

/* Productos
   Los precios corresponden a 1 unidad de la UnidadMedidaId indicada. */
INSERT INTO dbo.Productos
    (Id, Codigo, Nombre, CategoriaId, UnidadMedidaId,
     PrecioPorUnidadMedida, ExistenciaActual, ExistenciaMinima,
     ProveedorPrincipalId)
VALUES
    (@Producto1, N'RES001', N'Lomo de res', 1, 1,
     6500.00, 45.500, 10.000, @Proveedor1),
    (@Producto2, N'CER001', N'Costilla de cerdo', 2, 1,
     4800.00, 35.000, 8.000, @Proveedor1),
    (@Producto3, N'POL001', N'Pechuga de pollo', 3, 1,
     3900.00, 25.000, 5.000, @Proveedor2),
    (@Producto4, N'EMB001', N'Chorizo parrillero', 4, 4,
     2800.00, 20.000, 4.000, @Proveedor1),
    (@Producto5, N'PRO001', N'Hamburguesa artesanal', 5, 5,
     3600.00, 18.000, 4.000, @Proveedor1);

/*
   Fechas de prueba:
   FAC-000001 se crea dentro de la semana actual y se deja Pagada,
   permitiendo comprobar el reporte semanal inmediatamente.
*/
DECLARE @Hoy DATE = CONVERT(DATE, GETDATE());
DECLARE @InicioSemana DATE =
    DATEADD(
        DAY,
        -(DATEDIFF(DAY, CONVERT(DATE, '19000101', 112), @Hoy) % 7),
        @Hoy);

DECLARE @FechaFactura1 DATETIME2(0) =
    DATEADD(HOUR, 10, CAST(@InicioSemana AS DATETIME2(0)));

DECLARE @FechaFactura2 DATETIME2(0) =
    DATEADD(
        HOUR,
        14,
        CAST(
            CASE
                WHEN DATEADD(DAY, 1, @InicioSemana) <= @Hoy
                    THEN DATEADD(DAY, 1, @InicioSemana)
                ELSE @InicioSemana
            END
            AS DATETIME2(0)));

/* Factura 1: Pagada, 5% de descuento */
DECLARE @Subtotal1 DECIMAL(18,2) = 19350.00;
DECLARE @Descuento1 DECIMAL(18,2) =
    ROUND(@Subtotal1 * 5.00 / 100.00, 2);
DECLARE @Base1 DECIMAL(18,2) = @Subtotal1 - @Descuento1;
DECLARE @Iva1 DECIMAL(18,2) = ROUND(@Base1 * 13.00 / 100.00, 2);
DECLARE @Total1 DECIMAL(18,2) = @Base1 + @Iva1;

INSERT INTO dbo.Facturas
    (Id, NumeroFactura, FechaHoraEmision, ClienteId, EmpleadoId,
     MetodoPagoId, PorcentajeDescuento, EstadoId,
     Subtotal, MontoDescuento, BaseGravable, Iva, Total)
VALUES
    (@Factura1, N'FAC-000001', @FechaFactura1,
     @Cliente1, @Empleado1, 2, 5.00, 2,
     @Subtotal1, @Descuento1, @Base1, @Iva1, @Total1);

INSERT INTO dbo.DetallesFactura
    (Id, FacturaId, OrdenLinea, ProductoId, UnidadMedidaId,
     Cantidad, PrecioUnitario, SubtotalLinea)
VALUES
    ('90000000-0000-0000-0000-000000000001',
     @Factura1, 1, @Producto1, 1, 1.500, 6500.00, 9750.00),
    ('90000000-0000-0000-0000-000000000002',
     @Factura1, 2, @Producto2, 1, 2.000, 4800.00, 9600.00);

/* Factura 2: Pendiente, sin descuento */
DECLARE @Subtotal2 DECIMAL(18,2) = 17300.00;
DECLARE @Descuento2 DECIMAL(18,2) = 0.00;
DECLARE @Base2 DECIMAL(18,2) = @Subtotal2;
DECLARE @Iva2 DECIMAL(18,2) = ROUND(@Base2 * 13.00 / 100.00, 2);
DECLARE @Total2 DECIMAL(18,2) = @Base2 + @Iva2;

INSERT INTO dbo.Facturas
    (Id, NumeroFactura, FechaHoraEmision, ClienteId, EmpleadoId,
     MetodoPagoId, PorcentajeDescuento, EstadoId,
     Subtotal, MontoDescuento, BaseGravable, Iva, Total)
VALUES
    (@Factura2, N'FAC-000002', @FechaFactura2,
     @Cliente2, @Empleado2, 1, 0.00, 1,
     @Subtotal2, @Descuento2, @Base2, @Iva2, @Total2);

INSERT INTO dbo.DetallesFactura
    (Id, FacturaId, OrdenLinea, ProductoId, UnidadMedidaId,
     Cantidad, PrecioUnitario, SubtotalLinea)
VALUES
    ('90000000-0000-0000-0000-000000000003',
     @Factura2, 1, @Producto3, 1, 3.000, 3900.00, 11700.00),
    ('90000000-0000-0000-0000-000000000004',
     @Factura2, 2, @Producto4, 4, 2.000, 2800.00, 5600.00);
GO

/* Verificación rápida de los datos mínimos. */
SELECT 'Clientes' AS Entidad, COUNT(*) AS Cantidad FROM dbo.Clientes
UNION ALL
SELECT 'Empleados', COUNT(*) FROM dbo.Empleados
UNION ALL
SELECT 'Proveedores', COUNT(*) FROM dbo.Proveedores
UNION ALL
SELECT 'Productos', COUNT(*) FROM dbo.Productos
UNION ALL
SELECT 'Facturas', COUNT(*) FROM dbo.Facturas
UNION ALL
SELECT 'DetallesFactura', COUNT(*) FROM dbo.DetallesFactura;
GO

PRINT N'CarniceriaDb creada correctamente.';
GO
