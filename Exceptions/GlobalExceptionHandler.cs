using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ApiTrazabilidadEnvios.Exceptions;

namespace ApiTrazabilidadEnvios.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var (statusCode, title, detail) = exception switch
            {
                ReglaNegocioException ex => (
                    StatusCodes.Status400BadRequest,
                    "Regla de negocio no cumplida",
                    ex.Message
                ),

                RecursoNoEncontradoException ex => (
                    StatusCodes.Status404NotFound,
                    "Recurso no encontrado",
                    ex.Message
                ),

                ConflictoException ex => (
                    StatusCodes.Status409Conflict,
                    "Conflicto",
                    ex.Message
                ),

                _ => (
                    StatusCodes.Status500InternalServerError,
                    "Error interno del servidor",
                    "Ocurrió un error inesperado al procesar la solicitud."
                )
            };

            if (statusCode >= 500)
            {
                _logger.LogError(
                    exception,
                    "Se produjo un error inesperado.");
            }
            else
            {
                _logger.LogWarning(
                    "Solicitud rechazada: {Mensaje}",
                    exception.Message);
            }

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path
            };

            problemDetails.Extensions["traceId"] =
                httpContext.TraceIdentifier;

            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/problem+json";

            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                cancellationToken);

            return true;
        }
    }
}
