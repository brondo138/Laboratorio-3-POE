CREATE DATABASE InventatioDB;
GO

USE InventatioDB;
GO

CREATE TABLE Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Usuario NVARCHAR(50) NOT NULL,
    ContrasenaHash NVARCHAR(200) NOT NULL
);

CREATE TABLE Productos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Codigo NVARCHAR(50) NOT NULL,
    Categoria NVARCHAR(100) NOT NULL,
    PrecioUnitario DECIMAL(18,2) NOT NULL,
    Cantidad INT NOT NULL,
    StockMinimo INT NOT NULL
);