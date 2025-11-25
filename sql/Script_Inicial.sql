-- Script inicial MindHero (Parte 1)
-- Crea tablas en 3FN y agrega datos semilla

CREATE TABLE Usuarios (
    UsuarioId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(80) NOT NULL,
    Correo NVARCHAR(120) NOT NULL UNIQUE,
    ContrasenaHash NVARCHAR(255) NOT NULL,
    Rol NVARCHAR(20) NOT NULL CHECK (Rol IN ('Jugador','Admin')),
    FechaRegistro DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);

CREATE TABLE TiposReto (
    TipoRetoId INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL,
    Descripcion NVARCHAR(200) NULL
);

CREATE TABLE Retos (
    RetoId INT IDENTITY(1,1) PRIMARY KEY,
    TipoRetoId INT NOT NULL,
    Titulo NVARCHAR(100) NOT NULL,
    Dificultad NVARCHAR(10) NOT NULL CHECK (Dificultad IN ('Facil','Medio','Dificil')),
    XPBase INT NOT NULL,
    Activo BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_Retos_TiposReto FOREIGN KEY (TipoRetoId) REFERENCES TiposReto (TipoRetoId)
);

CREATE TABLE Sesiones (
    SesionId INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId INT NOT NULL,
    RetoId INT NOT NULL,
    FechaInicio DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    DuracionMinutos INT NOT NULL,
    IntentosUtilizados INT NOT NULL,
    Exito BIT NOT NULL,
    XPGanado INT NOT NULL,
    CONSTRAINT FK_Sesiones_Usuarios FOREIGN KEY (UsuarioId) REFERENCES Usuarios (UsuarioId),
    CONSTRAINT FK_Sesiones_Retos FOREIGN KEY (RetoId) REFERENCES Retos (RetoId)
);

-- Datos semilla
INSERT INTO TiposReto (Nombre, Descripcion) VALUES
('Memoria', 'Secuencias de memoria visual'),
('Atencion', 'Detección de patrones y tiempo de reacción');

INSERT INTO Retos (TipoRetoId, Titulo, Dificultad, XPBase) VALUES
(1, 'Secuencia de colores', 'Facil', 10),
(1, 'Memoriza patrones', 'Medio', 20),
(2, 'Encuentra el símbolo', 'Facil', 10),
(2, 'Reacción rápida', 'Dificil', 40);

INSERT INTO Usuarios (Nombre, Correo, ContrasenaHash, Rol) VALUES
('Ana Torres', 'ana.torres@example.com', 'hash_demo', 'Jugador'),
('Luis Méndez', 'luis.mendez@example.com', 'hash_demo', 'Admin');

INSERT INTO Sesiones (UsuarioId, RetoId, DuracionMinutos, IntentosUtilizados, Exito, XPGanado)
VALUES
(1, 1, 8, 2, 1, 18),
(1, 2, 12, 3, 0, 10),
(2, 4, 15, 1, 1, 40);
