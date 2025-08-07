
-- Tabla "Salon"
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'ReservaSalonesDb')
BEGIN
    
END
GO

USE [ReservaSalonesDb];
GO

-- Tabla "Salon"
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Salon')
BEGIN
    CREATE TABLE [dbo].[Salon] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Nombre] NVARCHAR(255) NOT NULL
    );
END
GO

-- Tabla "Cliente"
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Cliente')
BEGIN
    CREATE TABLE [dbo].[Cliente] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Nombre] NVARCHAR(255) NOT NULL,
        [Telefono] NVARCHAR(50) NOT NULL,
        [Email] NVARCHAR(255) NOT NULL
    );
END
GO

-- Tabla "Reserva" (contiene llaves foráneas a Salon y Cliente)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Reserva')
BEGIN
    CREATE TABLE [dbo].[Reserva] (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [SalonId] INT NOT NULL,
        [Fecha] DATE NOT NULL,
        [HoraInicio] TIME NOT NULL,
        [HoraFin] TIME NOT NULL,
        [ClienteId] INT NOT NULL,
        CONSTRAINT FK_Reserva_Salon FOREIGN KEY (SalonId) REFERENCES [dbo].[Salon](Id),
        CONSTRAINT FK_Reserva_Cliente FOREIGN KEY (ClienteId) REFERENCES [dbo].[Cliente](Id)
    );
END
GO