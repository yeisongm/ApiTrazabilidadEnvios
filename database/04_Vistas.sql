USE TrazabilidadEnvios;
GO

-- Estado actual del envio
CREATE VIEW dbo.vw_EstadoActualEnvio
AS
SELECT
    e.Id,
    e.NumeroGuia,
    ev.FechaHora  AS FechaUltimoEvento,
    es.Nombre     AS EstadoActual,
    u.Nombre      AS UbicacionActual
FROM dbo.Envio AS e
-- OUTER APPLY ejecuta la subconsulta para cada envío 
-- y conserva la fila aunque la subconsulta no devuelva nada. 
-- Así el envío sin eventos aparece con los campos de estado en NULL.
OUTER APPLY (
    SELECT TOP (1) ee.EstadoEnvioId, ee.UbicacionId, ee.FechaHora
    FROM dbo.EventoEnvio AS ee
    WHERE ee.EnvioId = e.Id
    ORDER BY ee.FechaHora DESC
) AS ev
LEFT JOIN dbo.EstadoEnvio AS es ON es.Id = ev.EstadoEnvioId
LEFT JOIN dbo.Ubicacion AS u    ON u.Id  = ev.UbicacionId
WHERE e.Estado = 1;
GO

-- ------------------------------------------------------------------------------------------------