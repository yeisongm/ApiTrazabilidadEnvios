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