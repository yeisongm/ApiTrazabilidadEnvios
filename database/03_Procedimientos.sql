USE TrazabilidadEnvios;
GO

-- Registrar eventos de un envio
CREATE OR ALTER PROCEDURE dbo.usp_RegistrarEvento
    @EnvioId        INT,
    @UbicacionId    INT,
    @EstadoEnvioId  INT,
    @FechaHora      DATETIME2 = NULL,
    @EventoEnvioId  INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Ahora        DATETIME2 = COALESCE(@FechaHora, SYSDATETIME());
    DECLARE @OrdenNuevo   TINYINT;
    DECLARE @OrdenMinimo  TINYINT;
    DECLARE @UltimaFecha  DATETIME2;
    DECLARE @UltimoOrden  TINYINT;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Bloquea la fila del envío hasta el COMMIT: dos registros simultáneos
        -- no pueden leer el mismo "último evento" e insertar en paralelo.
        IF NOT EXISTS (SELECT 1 FROM dbo.Envio WITH (UPDLOCK, HOLDLOCK)
                       WHERE Id = @EnvioId AND Estado = 1)
            THROW 50001, N'El envío no existe o está inactivo.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.Ubicacion
                       WHERE Id = @UbicacionId AND Estado = 1)
            THROW 50002, N'La ubicación no existe o está inactiva.', 1;

        SELECT @OrdenNuevo = Orden
        FROM dbo.EstadoEnvio
        WHERE Id = @EstadoEnvioId AND Estado = 1;

        IF @OrdenNuevo IS NULL
            THROW 50003, N'El estado no existe o está inactivo.', 1;

        SELECT @OrdenMinimo = MIN(Orden)
        FROM dbo.EstadoEnvio
        WHERE Estado = 1;

        SELECT @UltimaFecha = MAX(FechaHora)
        FROM dbo.EventoEnvio
        WHERE EnvioId = @EnvioId;

        IF @UltimaFecha IS NULL
        BEGIN
            -- Primer evento: solo puede ser el estado inicial
            IF @OrdenNuevo <> @OrdenMinimo
                THROW 50004, N'El primer evento del envío debe ser el estado inicial.', 1;
        END
        ELSE
        BEGIN
            SELECT @UltimoOrden = es.Orden
            FROM dbo.EventoEnvio AS ee
            JOIN dbo.EstadoEnvio AS es ON es.Id = ee.EstadoEnvioId
            WHERE ee.EnvioId = @EnvioId
              AND ee.FechaHora = @UltimaFecha;

            IF @Ahora <= @UltimaFecha
                THROW 50005, N'La fecha del evento debe ser posterior al último evento.', 1;

            -- Cambiar la condición de @OrdenNuevo <= @UltimoOrden por @OrdenNuevo <> @UltimoOrden + 1 si se quiere hacer paso a paso.
            IF @OrdenNuevo <= @UltimoOrden
                THROW 50004, N'Transición no válida: el estado debe avanzar respecto al último evento.', 1;
        END;

        INSERT INTO dbo.EventoEnvio (EnvioId, UbicacionId, EstadoEnvioId, FechaHora)
        VALUES (@EnvioId, @UbicacionId, @EstadoEnvioId, @Ahora);

        SET @EventoEnvioId = SCOPE_IDENTITY();

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO

-- ------------------------------------------------------------------------------------------------
-- CLIENTE

USE TrazabilidadEnvios;
GO

-- Registrar un Cliente
CREATE OR ALTER PROCEDURE dbo.usp_Cliente_Crear
    @Identificacion NVARCHAR(20),
    @Nombre         NVARCHAR(100),
    @Apellido       NVARCHAR(100),
    @Correo         NVARCHAR(254) = NULL,
    @Telefono       NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Cliente
    (
        Identificacion,
        Nombre,
        Apellido,
        Correo,
        Telefono
    )
    OUTPUT INSERTED.Id
    VALUES
    (
        @Identificacion,
        @Nombre,
        @Apellido,
        @Correo,
        @Telefono
    );
END;
GO

USE TrazabilidadEnvios;
GO
-- Actualizar cliente
CREATE OR ALTER PROCEDURE dbo.usp_Cliente_Actualizar
    @Id INT,
    @Identificacion NVARCHAR(20),
    @Nombre NVARCHAR(100),
    @Apellido NVARCHAR(100),
    @Correo NVARCHAR(254) = NULL,
    @Telefono NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Cliente
    SET
        Identificacion = @Identificacion,
        Nombre = @Nombre,
        Apellido = @Apellido,
        Correo = @Correo,
        Telefono = @Telefono
    OUTPUT INSERTED.Id
    WHERE Id = @Id
      AND Estado = 1;
END;
GO

USE TrazabilidadEnvios;
GO

-- Inactivar cliente
CREATE OR ALTER PROCEDURE dbo.usp_Cliente_Inactivar
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Cliente
    SET Estado = 0
    OUTPUT INSERTED.Id
    WHERE Id = @Id
      AND Estado = 1;
END;
GO

-- ------------------------------------------------------------------------------------------------
-- ENVIO
USE TrazabilidadEnvios;
GO

-- Crear envio
CREATE OR ALTER PROCEDURE dbo.usp_Envio_Crear
    @NumeroGuia VARCHAR(20),
    @PesoKg DECIMAL(10,2),
    @RemitenteId INT,
    @DestinatarioId INT,
    @DireccionDestinoId INT,
    @UbicacionInicialId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @EnvioId INT;
    DECLARE @EstadoRecibidoId INT;

    DECLARE @EnvioInsertado TABLE
    (
        Id INT NOT NULL
    );

    BEGIN TRY

        BEGIN TRANSACTION;

        -- 1. Validar los datos básicos.

        IF NULLIF(LTRIM(RTRIM(@NumeroGuia)), '') IS NULL
        BEGIN
            THROW 51001,
                'El número de guía es obligatorio.',
                1;
        END;

        IF @PesoKg IS NULL OR @PesoKg <= 0
        BEGIN
            THROW 51002,
                'El peso del envío debe ser mayor que cero.',
                1;
        END;

        IF @RemitenteId IS NULL OR @DestinatarioId IS NULL
        BEGIN
            THROW 51003,
                'Debe especificar el remitente y el destinatario.',
                1;
        END;

        -- 2. Validar los clientes activos.
        -- Se consultan en orden de ID para mantener un orden
        -- consistente al adquirir los bloqueos.

        DECLARE @PrimerClienteId INT =
            CASE
                WHEN @RemitenteId <= @DestinatarioId
                    THEN @RemitenteId
                ELSE @DestinatarioId
            END;

        DECLARE @SegundoClienteId INT =
            CASE
                WHEN @RemitenteId <= @DestinatarioId
                    THEN @DestinatarioId
                ELSE @RemitenteId
            END;

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Cliente WITH (UPDLOCK, HOLDLOCK)
            WHERE Id = @PrimerClienteId
              AND Estado = 1
        )
        BEGIN
            THROW 51004,
                'El remitente o destinatario no existe o está inactivo.',
                1;
        END;

        IF @SegundoClienteId <> @PrimerClienteId
           AND NOT EXISTS
           (
               SELECT 1
               FROM dbo.Cliente WITH (UPDLOCK, HOLDLOCK)
               WHERE Id = @SegundoClienteId
                 AND Estado = 1
           )
        BEGIN
            THROW 51004,
                'El remitente o destinatario no existe o está inactivo.',
                1;
        END;

        -- 3. Validar que la dirección esté activa
        -- y pertenezca al destinatario.

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Direccion WITH (UPDLOCK, HOLDLOCK)
            WHERE Id = @DireccionDestinoId
              AND ClienteId = @DestinatarioId
              AND Estado = 1
        )
        BEGIN
            THROW 51005,
                'La dirección no existe, está inactiva o no pertenece al destinatario.',
                1;
        END;

        -- 4. Validar que la ubicación inicial esté activa.

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Ubicacion WITH (UPDLOCK, HOLDLOCK)
            WHERE Id = @UbicacionInicialId
              AND Estado = 1
        )
        BEGIN
            THROW 51006,
                'La ubicación inicial no existe o está inactiva.',
                1;
        END;

        -- 5. Obtener el ID del estado activo Recibido.

        SELECT @EstadoRecibidoId = Id
        FROM dbo.EstadoEnvio WITH (UPDLOCK, HOLDLOCK)
        WHERE Nombre = N'Recibido'
          AND Estado = 1;

        IF @EstadoRecibidoId IS NULL
        BEGIN
            THROW 51007,
                'No existe un estado activo llamado Recibido.',
                1;
        END;

        -- 6. Insertar el envío y recuperar su ID.

        INSERT INTO dbo.Envio
        (
            NumeroGuia,
            PesoKg,
            RemitenteId,
            DestinatarioId,
            DireccionDestinoId
        )
        OUTPUT INSERTED.Id
        INTO @EnvioInsertado (Id)
        VALUES
        (
            @NumeroGuia,
            @PesoKg,
            @RemitenteId,
            @DestinatarioId,
            @DireccionDestinoId
        );

        SELECT @EnvioId = Id
        FROM @EnvioInsertado;

        -- 7. Registrar el primer evento del envío.

        INSERT INTO dbo.EventoEnvio
        (
            EnvioId,
            UbicacionId,
            EstadoEnvioId,
            FechaHora
        )
        VALUES
        (
            @EnvioId,
            @UbicacionInicialId,
            @EstadoRecibidoId,
            SYSDATETIME()
        );

        -- 8. Confirmar ambas operaciones.

        COMMIT TRANSACTION;

        -- 9. Devolver el ID del envío creado.

        SELECT @EnvioId AS Id;

    END TRY
    BEGIN CATCH

        IF XACT_STATE() <> 0
        BEGIN
            ROLLBACK TRANSACTION;
        END;

        THROW;

    END CATCH;
END;
GO

-- ------------------------------------------------------------------------------------------------

-- EVENTO
USE TrazabilidadEnvios;
GO

-- Crear un evento
CREATE OR ALTER PROCEDURE dbo.usp_EventoEnvio_Registrar
    @EnvioId INT,
    @UbicacionId INT,
    @EstadoEnvioId INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @EnvioEncontrado INT;
    DECLARE @OrdenActual INT;
    DECLARE @OrdenNuevo INT;
    DECLARE @OrdenFinal INT;

    DECLARE @FechaHoraAnterior DATETIME2(7);
    DECLARE @FechaHoraEvento DATETIME2(7);

    DECLARE @EventoInsertado TABLE
    (
        Id INT NOT NULL
    );

    DECLARE @EventoEnvioId INT;

    BEGIN TRY

        BEGIN TRANSACTION;

        -- 1. Verificar que el envío exista y esté activo.
        -- Bloqueamos su registro para serializar los eventos
        -- que intenten registrarse simultáneamente.

        SELECT @EnvioEncontrado = Id
        FROM dbo.Envio WITH (UPDLOCK, HOLDLOCK)
        WHERE Id = @EnvioId
          AND Estado = 1;

        IF @EnvioEncontrado IS NULL
        BEGIN
            THROW 51101, 'El envío no existe o está inactivo.', 1;
        END;

        -- 2. Verificar que la ubicación exista y esté activa.

        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.Ubicacion WITH (HOLDLOCK)
            WHERE Id = @UbicacionId
              AND Estado = 1
        )
        BEGIN
            THROW 51102, 'La ubicación no existe o está inactiva.', 1;
        END;

        -- 3. Verificar que el estado solicitado exista y esté activo.

        SELECT @OrdenNuevo = Orden
        FROM dbo.EstadoEnvio WITH (HOLDLOCK)
        WHERE Id = @EstadoEnvioId
          AND Estado = 1;

        IF @OrdenNuevo IS NULL
        BEGIN
            THROW 51103, 'El estado de envío no existe o está inactivo.', 1;
        END;

        -- 4. Obtener el último evento activo del envío.

        SELECT TOP (1)
            @OrdenActual = EE.Orden,
            @FechaHoraAnterior = EV.FechaHora
        FROM dbo.EventoEnvio EV WITH (UPDLOCK, HOLDLOCK)
        INNER JOIN dbo.EstadoEnvio EE
            ON EE.Id = EV.EstadoEnvioId
        WHERE EV.EnvioId = @EnvioId
          AND EV.Estado = 1
        ORDER BY EV.FechaHora DESC, EV.Id DESC;

        IF @OrdenActual IS NULL
        BEGIN
            THROW 51104, 'El envío no tiene un evento activo que permita determinar su estado actual.', 1;
        END;

        -- 5. Obtener el orden del último estado activo del catálogo.
        -- El estado con mayor orden se considera el estado final.

        SELECT @OrdenFinal = MAX(Orden)
        FROM dbo.EstadoEnvio WITH (HOLDLOCK)
        WHERE Estado = 1;

        IF @OrdenFinal IS NULL
        BEGIN
            THROW 51105, 'No existen estados de envío activos.', 1;
        END;

        -- 6. Impedir nuevos acontecimientos después
        -- de alcanzar el estado final.

        IF @OrdenActual >= @OrdenFinal
        BEGIN
            THROW 51106, 'El envío ya alcanzó su estado final y no admite nuevos eventos.', 1;
        END;

        -- 7. Impedir retroceder de estado.

        IF @OrdenNuevo < @OrdenActual
        BEGIN
            THROW 51107, 'No se permite retroceder a un estado anterior.', 1;
        END;

        -- 8. Impedir saltarse estados intermedios.
        -- Se permite repetir el estado actual o avanzar
        -- exactamente un nivel.

        IF @OrdenNuevo > (@OrdenActual + 1)
        BEGIN
            THROW 51108, 'No se permite omitir estados intermedios del envío.', 1;
        END;

        -- 9. Obtener la fecha y hora del nuevo acontecimiento.
        -- Garantizar que sea posterior al evento anterior,
        -- incluso si SYSDATETIME devuelve el mismo instante.

        SET @FechaHoraEvento = SYSDATETIME();

        IF @FechaHoraAnterior IS NOT NULL
           AND @FechaHoraEvento <= @FechaHoraAnterior
        BEGIN
            SET @FechaHoraEvento = DATEADD(NANOSECOND, 100, @FechaHoraAnterior);
        END;

        -- 10. Insertar el nuevo evento.

        INSERT INTO dbo.EventoEnvio
        (
            EnvioId,
            UbicacionId,
            EstadoEnvioId,
            FechaHora
        )
        OUTPUT INSERTED.Id
        INTO @EventoInsertado (Id)
        VALUES
        (
            @EnvioId,
            @UbicacionId,
            @EstadoEnvioId,
            @FechaHoraEvento
        );

        SELECT @EventoEnvioId = Id
        FROM @EventoInsertado;

        -- 11. Confirmar la transacción.

        COMMIT TRANSACTION;

        -- 12. Devolver el identificador del evento creado.

        SELECT @EventoEnvioId AS Id;

    END TRY
    BEGIN CATCH

        IF XACT_STATE() <> 0
        BEGIN
            ROLLBACK TRANSACTION;
        END;

        THROW;

    END CATCH;
END;
GO