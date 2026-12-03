USE master;
GO

IF DB_ID(N'TrazabilidadEnvios') IS NULL
    CREATE DATABASE TrazabilidadEnvios;
GO

USE TrazabilidadEnvios;
GO

CREATE TABLE Departamento (
    Id      INT           NOT NULL IDENTITY(1,1),
    Nombre  NVARCHAR(100) NOT NULL,
    Estado  BIT           NOT NULL 
    CONSTRAINT DF_Departamento_Estado DEFAULT (1),
    CONSTRAINT PK_Departamento PRIMARY KEY (Id),
    CONSTRAINT UQ_Departamento_Nombre UNIQUE (Nombre)
);
GO

CREATE TABLE Ciudad (
    Id             INT           NOT NULL IDENTITY(1,1),
    Nombre         NVARCHAR(100) NOT NULL,
    DepartamentoId INT           NOT NULL,
    Estado         BIT           NOT NULL 
    CONSTRAINT DF_Ciudad_Estado DEFAULT (1),
    CONSTRAINT PK_Ciudad PRIMARY KEY (Id),
    CONSTRAINT FK_Ciudad_Departamento FOREIGN KEY (DepartamentoId) REFERENCES Departamento (Id),
    CONSTRAINT UQ_Ciudad_Nombre_Departamento UNIQUE (Nombre, DepartamentoId)
);
GO

CREATE TABLE TipoUbicacion (
    Id      INT           NOT NULL IDENTITY(1,1),
    Nombre  NVARCHAR(50)  NOT NULL,
    Estado  BIT           NOT NULL CONSTRAINT DF_TipoUbicacion_Estado DEFAULT (1),
    CONSTRAINT PK_TipoUbicacion PRIMARY KEY (Id),
    CONSTRAINT UQ_TipoUbicacion_Nombre UNIQUE (Nombre)
);
GO

CREATE TABLE EstadoEnvio (
    Id      INT           NOT NULL IDENTITY(1,1),
    Nombre  NVARCHAR(50)  NOT NULL,
    Orden   TINYINT       NOT NULL,
    Estado  BIT           NOT NULL CONSTRAINT DF_EstadoEnvio_Estado DEFAULT (1),
    CONSTRAINT PK_EstadoEnvio PRIMARY KEY (Id),
    CONSTRAINT UQ_EstadoEnvio_Nombre UNIQUE (Nombre),
    CONSTRAINT UQ_EstadoEnvio_Orden UNIQUE (Orden),
    CONSTRAINT CK_EstadoEnvio_Orden CHECK (Orden > 0)
);
GO

CREATE TABLE Cliente (
    Id              INT            NOT NULL IDENTITY(1,1),
    Identificacion  NVARCHAR(20)   NOT NULL,
    Nombre          NVARCHAR(100)  NOT NULL,
    Apellido        NVARCHAR(100)  NOT NULL,
    Correo          NVARCHAR(254)  NULL,
    Telefono        NVARCHAR(20)   NULL,
    Estado          BIT            NOT NULL CONSTRAINT DF_Cliente_Estado DEFAULT (1),
    CONSTRAINT PK_Cliente PRIMARY KEY (Id),
    CONSTRAINT UQ_Cliente_Identificacion UNIQUE (Identificacion),
    CONSTRAINT CK_Cliente_Identificacion CHECK (LEN(Identificacion) > 0),
    CONSTRAINT CK_Cliente_Contacto CHECK (Correo IS NOT NULL OR Telefono IS NOT NULL),
    CONSTRAINT CK_Cliente_Correo CHECK (Correo LIKE N'%_@_%._%')
);
GO

-- Correo es opcional pero, si existe, no puede repetirse
CREATE UNIQUE NONCLUSTERED INDEX UX_Cliente_Correo
    ON Cliente (Correo)
    WHERE Correo IS NOT NULL;
GO

CREATE TABLE Ubicacion (
    Id                  INT            NOT NULL IDENTITY(1,1),
    Nombre              NVARCHAR(150)  NOT NULL,
    TipoUbicacionId     INT            NOT NULL,
    CiudadUbicacionId   INT            NOT NULL,
    Estado              BIT            NOT NULL CONSTRAINT DF_Ubicacion_Estado DEFAULT (1),
    CONSTRAINT PK_Ubicacion PRIMARY KEY (Id),
    CONSTRAINT FK_Ubicacion_TipoUbicacion FOREIGN KEY (TipoUbicacionId) REFERENCES TipoUbicacion (Id),
    CONSTRAINT FK_Ubicacion_CiudadUbicacion FOREIGN KEY (CiudadUbicacionId) REFERENCES Ciudad (Id),
    CONSTRAINT UQ_Ubicacion_Nombre_Ciudad UNIQUE (Nombre, CiudadUbicacionId)
);
GO

CREATE TABLE Direccion (
    Id               INT            NOT NULL IDENTITY(1,1),
    Descripcion      NVARCHAR(200)  NOT NULL,
    ClienteId        INT            NOT NULL,
    CiudadDestinoId  INT            NOT NULL,
    Estado           BIT            NOT NULL CONSTRAINT DF_Direccion_Estado DEFAULT (1),
    CONSTRAINT PK_Direccion PRIMARY KEY (Id),
    CONSTRAINT FK_Direccion_Cliente FOREIGN KEY (ClienteId) REFERENCES Cliente (Id),
    CONSTRAINT FK_Direccion_CiudadDestino FOREIGN KEY (CiudadDestinoId) REFERENCES Ciudad (Id),
    -- Necesaria como destino de la FK compuesta desde Envio
    CONSTRAINT UQ_Direccion_Id_Cliente UNIQUE (Id, ClienteId)
);
GO

CREATE TABLE Envio (
    Id                  INT            NOT NULL IDENTITY(1,1),
    NumeroGuia          VARCHAR(20)    NOT NULL,
    FechaCreacion       DATETIME2      NOT NULL CONSTRAINT DF_Envio_FechaCreacion DEFAULT (SYSDATETIME()),
    PesoKg              DECIMAL(10,2)  NOT NULL,
    RemitenteId         INT            NOT NULL,
    DestinatarioId      INT            NOT NULL,
    DireccionDestinoId  INT            NOT NULL,
    Estado              BIT            NOT NULL CONSTRAINT DF_Envio_Estado DEFAULT (1),
    CONSTRAINT PK_Envio PRIMARY KEY (Id),
    CONSTRAINT UQ_Envio_NumeroGuia UNIQUE (NumeroGuia),
    CONSTRAINT CK_Envio_PesoKg CHECK (PesoKg > 0),
    CONSTRAINT FK_Envio_Remitente FOREIGN KEY (RemitenteId) REFERENCES Cliente (Id),
    CONSTRAINT FK_Envio_Destinatario FOREIGN KEY (DestinatarioId) REFERENCES Cliente (Id),
    -- La dirección de destino debe pertenecer al destinatario
    CONSTRAINT FK_Envio_DireccionDestino FOREIGN KEY (DireccionDestinoId, DestinatarioId)
        REFERENCES Direccion (Id, ClienteId)
);
GO

CREATE TABLE EventoEnvio (
    Id             INT       NOT NULL IDENTITY(1,1),
    EnvioId        INT       NOT NULL,
    UbicacionId    INT       NOT NULL,
    EstadoEnvioId  INT       NOT NULL,
    FechaHora      DATETIME2 NOT NULL,
    Estado         BIT       NOT NULL CONSTRAINT DF_EventoEnvio_Estado DEFAULT (1),
    CONSTRAINT PK_EventoEnvio PRIMARY KEY (Id),
    CONSTRAINT FK_EventoEnvio_Envio FOREIGN KEY (EnvioId) REFERENCES Envio (Id),
    CONSTRAINT FK_EventoEnvio_Ubicacion FOREIGN KEY (UbicacionId) REFERENCES Ubicacion (Id),
    CONSTRAINT FK_EventoEnvio_EstadoEnvio FOREIGN KEY (EstadoEnvioId) REFERENCES EstadoEnvio (Id),
    -- Un envío no puede tener dos eventos en el mismo instante.
    -- Esta restricción también indexa EnvioId, así que no necesita índice propio.
    CONSTRAINT UQ_EventoEnvio_Envio_FechaHora UNIQUE (EnvioId, FechaHora)
);
GO

-- Índices en columnas FK (SQL Server no los crea automáticamente)
CREATE INDEX IX_Ciudad_DepartamentoId       ON Ciudad (DepartamentoId);
CREATE INDEX IX_Ubicacion_TipoUbicacionId   ON Ubicacion (TipoUbicacionId);
CREATE INDEX IX_Ubicacion_CiudadUbicacionId ON Ubicacion (CiudadUbicacionId);
CREATE INDEX IX_Direccion_ClienteId         ON Direccion (ClienteId);
CREATE INDEX IX_Direccion_CiudadDestinoId   ON Direccion (CiudadDestinoId);
CREATE INDEX IX_Envio_RemitenteId           ON Envio (RemitenteId);
CREATE INDEX IX_Envio_DestinatarioId        ON Envio (DestinatarioId);
CREATE INDEX IX_Envio_DireccionDestino      ON Envio (DireccionDestinoId, DestinatarioId);
CREATE INDEX IX_EventoEnvio_UbicacionId     ON EventoEnvio (UbicacionId);
CREATE INDEX IX_EventoEnvio_EstadoEnvioId   ON EventoEnvio (EstadoEnvioId);
GO


-- Eliminar la base de datos
/*
USE master;
GO

-- SOLO DESARROLLO: borra la base y todos sus datos
IF DB_ID(N'TrazabilidadEnvios') IS NOT NULL
BEGIN
    ALTER DATABASE TrazabilidadEnvios SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE TrazabilidadEnvios;
END
GO
*/