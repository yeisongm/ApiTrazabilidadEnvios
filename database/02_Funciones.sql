USE TrazabilidadEnvios;
GO
-- CLIENTES
-- Función para consultar todos los clientes activos,
-- o solo los que coincidan con el Id enviado por parámetros.
CREATE OR ALTER FUNCTION dbo.fn_Cliente_ConsultarActivos
(
    @Id INT
)
RETURNS TABLE
AS
RETURN
(
    SELECT
        Id,
        Identificacion,
        Nombre,
        Apellido,
        Correo,
        Telefono,
        Estado
    FROM dbo.Cliente
    WHERE Estado = 1
      AND (@Id IS NULL OR Id = @Id)
);
GO

-- ------------------------------------------------------------------------------------------------
-- EVENTOS
USE TrazabilidadEnvios;
GO

CREATE OR ALTER FUNCTION dbo.fn_Envio_ConsultarHistorialEventos
(
    @EnvioId INT
)
RETURNS TABLE
AS
RETURN
(
    SELECT
        EV.Id,
        EV.EnvioId,
        EV.UbicacionId,
        EV.EstadoEnvioId,
        EV.FechaHora,
        EV.Estado,

        EE.Nombre AS EstadoEnvioNombre,

        U.Nombre AS UbicacionNombre,

        C.Nombre AS CiudadNombre

    FROM dbo.EventoEnvio EV

    INNER JOIN dbo.EstadoEnvio EE
        ON EE.Id = EV.EstadoEnvioId

    INNER JOIN dbo.Ubicacion U
        ON U.Id = EV.UbicacionId

    INNER JOIN dbo.Ciudad C
        ON C.Id = U.CiudadUbicacionId

    WHERE EV.EnvioId = @EnvioId
        AND EV.Estado = 1
);
GO

-- ------------------------------------------------------------------------------------------------
-- DIRECCION

USE TrazabilidadEnvios;
GO

CREATE OR ALTER FUNCTION dbo.fn_Direccion_ConsultarActivasPorCliente
(
    @ClienteId INT
)
RETURNS TABLE
AS
RETURN
(
    SELECT
        D.Id,
        D.Descripcion,
        D.ClienteId,
        D.CiudadDestinoId,
        D.Estado,
        C.Nombre AS CiudadDestino,
        DP.Nombre AS DepartamentoDestino

    FROM dbo.Direccion D

    INNER JOIN dbo.Ciudad C
        ON C.Id = D.CiudadDestinoId

    INNER JOIN dbo.Departamento DP
        ON DP.Id = C.DepartamentoId

    WHERE D.ClienteId = @ClienteId
      AND D.Estado = 1
      AND C.Estado = 1
      AND DP.Estado = 1
);
GO

-- ------------------------------------------------------------------------------------------------
-- UBICACIÓN

USE TrazabilidadEnvios;
GO

CREATE OR ALTER FUNCTION dbo.fn_Ubicacion_ConsultarActivas
(
)
RETURNS TABLE
AS
RETURN
(

    SELECT
        U.Id,
        U.Nombre,
        U.TipoUbicacionId,
        U.CiudadUbicacionId,
        U.Estado,
        TU.Nombre AS TipoUbicacionNombre,
        C.Nombre AS CiudadUbicacionNombre,
        D.Nombre AS DepartamentoUbicacionNombre
    FROM Ubicacion U
    INNER JOIN TipoUbicacion TU
        ON TU.Id = U.TipoUbicacionId
    INNER JOIN Ciudad C
        ON C.Id = U.CiudadUbicacionId
    INNER JOIN Departamento D
        ON D.Id = C.DepartamentoId
    WHERE U.Estado = 1
      AND TU.Estado = 1
      AND C.Estado = 1
      AND D.Estado = 1

);
GO

-- ------------------------------------------------------------------------------------------------
-- ESTADOENVIO
USE TrazabilidadEnvios;
GO

CREATE OR ALTER FUNCTION dbo.fn_EstadoEnvio_ConsultarActivos
(
)
RETURNS TABLE
AS
RETURN
(
    SELECT
        Id,
        Nombre,
        Orden,
        Estado
    FROM dbo.EstadoEnvio
    WHERE Estado = 1
);
GO