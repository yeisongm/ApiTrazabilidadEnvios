USE TrazabilidadEnvios;
GO

-- Función para consultar todos los clientes activos,
-- o solo los que coincidan con el Id enviado por parámetros.
CREATE OR ALTER FUNCTION dbo.fn_ConsultarClientesActivos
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