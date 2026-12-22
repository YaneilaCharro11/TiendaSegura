CREATE DATABASE TiendaSegura;
GO
USE TiendaSegura;
GO
CREATE TABLE Usuarios (
  Id INT IDENTITY PRIMARY KEY,
  Usuario NVARCHAR(50) UNIQUE NOT NULL,
  Contrasena NVARCHAR(200) NOT NULL,
  Rol NVARCHAR(20) NOT NULL,
  IntentosFallidos INT NOT NULL DEFAULT 0,
  BloqueadoHasta DATETIME NULL);
CREATE TABLE Clientes (
  Id INT IDENTITY PRIMARY KEY,
  Nombre NVARCHAR(100) NOT NULL,
  Cedula NVARCHAR(10) NOT NULL,
  Correo NVARCHAR(100),
  Telefono NVARCHAR(15));
INSERT INTO Usuarios (Usuario, Contrasena, Rol) VALUES
  ('admin', 'admin123', 'Admin'),
  ('vendedor', 'vend123', 'Vendedor');
INSERT INTO Clientes (Nombre, Cedula, Correo, Telefono) VALUES
  ('Ana Pérez', '1712345678', 'ana@correo.com', '0991111111'),
  ('Luis Mora', '1723456789', 'luis@correo.com', '0992222222'),
  ('Carla Ruiz', '1734567890', 'carla@correo.com', '0993333333');