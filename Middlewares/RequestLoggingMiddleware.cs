using Microsoft.AspNetCore.Mvc.ApplicationParts;
using System.Diagnostics;

namespace ApiTrazabilidadEnvios.Middlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Iniciar el cronómetro para medir el tiempo de ejecución
            Stopwatch sw = Stopwatch.StartNew();

            Console.WriteLine($"[Middleware] Request: {context.Request.Path}");

            await _next(context);

            // Detener el cronómetro
            sw.Stop();

            //Obtener los resultados
            TimeSpan ts = sw.Elapsed;
            string tiempoTranscurrido = string.Format(
                "{0:00}:{1:00}:{2:00}.{3:00}", 
                ts.Hours, 
                ts.Minutes, 
                ts.Seconds,
                ts.Milliseconds / 10);

            Console.WriteLine($"[Middleware] Tiempo de ejecución: {tiempoTranscurrido}");

            Console.WriteLine($"[Middleware] Milisegundos: {ts.TotalMilliseconds}");

            Console.WriteLine($"[Middleware] Response: {context.Response.StatusCode}");
        }
    }

    public static class RequestLogginMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app) => app.UseMiddleware<RequestLoggingMiddleware>();
    }

}
