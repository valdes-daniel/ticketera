-- =============================================
-- Ticketera - Esquema de base de datos
-- Se puede ejecutar varias veces: borra y recrea las tablas
-- =============================================

IF DB_ID('Ticketera') IS NULL
    CREATE DATABASE Ticketera;
GO

USE Ticketera;
GO

-- Borrar en orden inverso a las dependencias
DROP TABLE IF EXISTS HistorialTickets;
DROP TABLE IF EXISTS Comentarios;
DROP TABLE IF EXISTS Tickets;
DROP TABLE IF EXISTS Usuarios;
DROP TABLE IF EXISTS Estados;
DROP TABLE IF EXISTS Prioridades;
DROP TABLE IF EXISTS Areas;
GO

-- Áreas solicitantes (Finanzas, Marketing, etc.)
CREATE TABLE Areas (
    Id      INT IDENTITY(1,1) PRIMARY KEY,
    Nombre  NVARCHAR(100) NOT NULL UNIQUE
);

-- Usuarios con su rol en el sistema
CREATE TABLE Usuarios (
    Id             INT IDENTITY(1,1) PRIMARY KEY,
    Nombre         NVARCHAR(150) NOT NULL,
    Email          NVARCHAR(200) NOT NULL UNIQUE,
    Rol            NVARCHAR(20)  NOT NULL
                   CHECK (Rol IN ('Solicitante', 'Agente', 'Admin')),
    AreaId         INT NULL REFERENCES Areas(Id),
    Activo         BIT NOT NULL DEFAULT 1,
    FechaCreacion  DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

-- Prioridades con sus tiempos de SLA (en minutos)
CREATE TABLE Prioridades (
    Id                      INT PRIMARY KEY,
    Nombre                  NVARCHAR(20) NOT NULL UNIQUE,
    SlaPrimeraRespuestaMin  INT NOT NULL,
    SlaResolucionMin        INT NOT NULL
);

-- Estados del ciclo de vida del ticket
CREATE TABLE Estados (
    Id       INT PRIMARY KEY,
    Nombre   NVARCHAR(30) NOT NULL UNIQUE,
    EsFinal  BIT NOT NULL DEFAULT 0
);

-- Tickets
CREATE TABLE Tickets (
    Id                     INT IDENTITY(1,1) PRIMARY KEY,
    Titulo                 NVARCHAR(200) NOT NULL,
    Descripcion            NVARCHAR(MAX) NOT NULL,
    Tipo                   NVARCHAR(20)  NOT NULL
                           CHECK (Tipo IN ('Incidente', 'Requerimiento')),
    AreaId                 INT NOT NULL REFERENCES Areas(Id),
    PrioridadId            INT NOT NULL REFERENCES Prioridades(Id),
    EstadoId               INT NOT NULL REFERENCES Estados(Id),
    SolicitanteId          INT NOT NULL REFERENCES Usuarios(Id),
    AgenteId               INT NULL     REFERENCES Usuarios(Id),
    FechaCreacion          DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    FechaPrimeraRespuesta  DATETIME2 NULL,   -- clave para el KPI de respuesta
    FechaResolucion        DATETIME2 NULL,   -- clave para el KPI de resolución
    FechaCierre            DATETIME2 NULL
);

CREATE INDEX IX_Tickets_EstadoId      ON Tickets(EstadoId);
CREATE INDEX IX_Tickets_AgenteId      ON Tickets(AgenteId);
CREATE INDEX IX_Tickets_FechaCreacion ON Tickets(FechaCreacion);

-- Comentarios del ticket (EsInterno = solo visible para agentes)
CREATE TABLE Comentarios (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    TicketId   INT NOT NULL REFERENCES Tickets(Id) ON DELETE CASCADE,
    UsuarioId  INT NOT NULL REFERENCES Usuarios(Id),
    Texto      NVARCHAR(MAX) NOT NULL,
    EsInterno  BIT NOT NULL DEFAULT 0,
    Fecha      DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

-- Historial de cambios (quién cambió qué y cuándo)
CREATE TABLE HistorialTickets (
    Id             INT IDENTITY(1,1) PRIMARY KEY,
    TicketId       INT NOT NULL REFERENCES Tickets(Id) ON DELETE CASCADE,
    UsuarioId      INT NOT NULL REFERENCES Usuarios(Id),
    Campo          NVARCHAR(50)  NOT NULL,   -- ej: 'Estado', 'Agente', 'Prioridad'
    ValorAnterior  NVARCHAR(200) NULL,
    ValorNuevo     NVARCHAR(200) NULL,
    Fecha          DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO