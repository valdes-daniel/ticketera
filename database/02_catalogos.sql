-- =============================================
-- Ticketera - Datos base (catálogos y usuarios)
-- Ejecutar después de 01_schema.sql
-- =============================================

USE Ticketera;
GO

-- Prioridades y SLA (minutos corridos)
-- Crítica: 1 h respuesta / 4 h resolución
-- Alta:    4 h / 1 día
-- Media:   8 h / 3 días
-- Baja:    1 día / 5 días
INSERT INTO Prioridades (Id, Nombre, SlaPrimeraRespuestaMin, SlaResolucionMin) VALUES
(1, N'Crítica',   60,   240),
(2, N'Alta',     240,  1440),
(3, N'Media',    480,  4320),
(4, N'Baja',    1440,  7200);

INSERT INTO Estados (Id, Nombre, EsFinal) VALUES
(1, N'Abierto',   0),
(2, N'En curso',  0),
(3, N'En espera', 0),
(4, N'Resuelto',  0),
(5, N'Cerrado',   1);

INSERT INTO Areas (Nombre) VALUES
(N'Finanzas'),
(N'Marketing'),
(N'Comercial'),
(N'Operaciones'),
(N'Recursos Humanos'),
(N'TI');

-- Usuarios ficticios
INSERT INTO Usuarios (Nombre, Email, Rol, AreaId) VALUES
(N'Admin Sistema',     N'admin@ticketera.local',      'Admin',       6),
(N'Camila Rojas',      N'camila.rojas@ticketera.local',  'Agente',   6),
(N'Felipe Muñoz',      N'felipe.munoz@ticketera.local',  'Agente',   6),
(N'Valentina Soto',    N'valentina.soto@ticketera.local','Agente',   6),
(N'Javiera Pérez',     N'javiera.perez@ticketera.local', 'Solicitante', 1),
(N'Matías González',   N'matias.gonzalez@ticketera.local','Solicitante', 2),
(N'Constanza Díaz',    N'constanza.diaz@ticketera.local','Solicitante', 3),
(N'Benjamín Fuentes',  N'benjamin.fuentes@ticketera.local','Solicitante', 4),
(N'Francisca Torres',  N'francisca.torres@ticketera.local','Solicitante', 5);
GO