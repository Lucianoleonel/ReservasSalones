
-- Creación de la base de datos si no existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'ReservaSalonesDb')
BEGIN
    CREATE DATABASE ReservaSalonesDb;
    PRINT 'Base de datos ReservaSalones creada exitosamente.';

END
ELSE
BEGIN
    PRINT 'La base de datos ReservaSalones ya existe.';
END
GO

USE ReservaSalonesDb;
GO
-- Creación de tabla Salones con verificación
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Salones')
BEGIN
   -- Script de creación de tablas
    CREATE TABLE Salones (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Nombre NVARCHAR(500),
        Capacidad INT NOT NULL,
        Descripcion NVARCHAR(500),
        Activo BIT DEFAULT 1
    );
    PRINT 'Tabla Salones creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla Salones ya existe.';
END
GO

-- Creación de tabla Clientes con verificación
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Clientes')
BEGIN
    CREATE TABLE Clientes (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Nombre NVARCHAR(100) NOT NULL,
        Telefono NVARCHAR(20),
        Email NVARCHAR(100)
    );
    PRINT 'Tabla Clientes creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla Clientes ya existe.';
END
GO

-- Creación de tabla Reservas con verificación
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Reservas')
BEGIN
    CREATE TABLE [dbo].[Reservas] (
        [Id]         INT      IDENTITY (1, 1) NOT NULL,
        [SalonId]    INT      NOT NULL,
        [Fecha]      DATE     NOT NULL,
        [HoraInicio] TIME (7) NOT NULL,
        [HoraFin]    TIME (7) NOT NULL,
        [ClienteId]  INT      NOT NULL

        -- Faltan estas relaciones en tu script actual:
    CONSTRAINT FK_Reserva_Salon FOREIGN KEY (SalonId) REFERENCES Salones(Id),
    CONSTRAINT FK_Reserva_Cliente FOREIGN KEY (ClienteId) REFERENCES Clientes(Id),
    );

    PRINT 'Tabla Reservas creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla Reservas ya existe.';
END
GO


-- Datos iniciales
INSERT INTO Salones (Nombre, Capacidad, Descripcion) VALUES 
('Salón Fiesta', 30, 'Salón principal con decoración infantil'),
('Salón Premium', 50, 'Salón con terraza y jardín'),
('Salón Íntimo', 15, 'Para celebraciones pequeñas');

INSERT INTO Clientes (Nombre, Telefono, Email) VALUES 
('María González', '+5491112345678', 'maria@example.com'),
('Carlos López', '+5491123456789', 'carlos@example.com'),
('Ana Martínez', '+5491134567890', 'ana@example.com');