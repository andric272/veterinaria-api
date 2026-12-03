CREATE DATABASE VeterinariaBD;
GO

USE VeterinariaBD;
GO

CREATE TABLE dbo.Duenos (
    IdDueno INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(30) NULL
);
GO

CREATE TABLE dbo.Mascotas (
    IdMascota INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Especie NVARCHAR(50) NOT NULL,
    IdDueno INT NOT NULL,
    CONSTRAINT FK_Mascotas_Duenos FOREIGN KEY (IdDueno)
        REFERENCES dbo.Duenos(IdDueno)
);
GO
