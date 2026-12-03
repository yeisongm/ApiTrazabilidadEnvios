using System.Net.Http.Headers;
using System.Text;

namespace ApiTrazabilidadEnvios.Middlewares
{
    public class BasicAuthMiddleware
    {
        private readonly RequestDelegate next;

        // Usuario y contraseña "hardcodeados" para la autenticación básica
        private readonly string username = "admin";
        private readonly string password = "12345";

        public BasicAuthMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path.Value?.Contains("swagger", StringComparison.OrdinalIgnoreCase) == true
                || context.Request.Path.Value?.Contains("openapi", StringComparison.OrdinalIgnoreCase) == true)
            {
                await next(context);
                return;
            }

            if (!AuthenticationHeaderValue.TryParse(context.Request.Headers.Authorization, out var authHeader)
                || !authHeader.Scheme.Equals("Basic", StringComparison.OrdinalIgnoreCase)
                || string.IsNullOrWhiteSpace(authHeader.Parameter))
            {
                await WriteUnauthorized(context);
                return;
            }

            try
            {
                var credentialBytes = Convert.FromBase64String(authHeader.Parameter);
                var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);

                if (credentials.Length == 2
                    && credentials[0] == this.username
                    && credentials[1] == this.password)
                {
                    await next(context);
                    return;
                }
            }
            catch (FormatException)
            {
                // La credencial no contiene una cadena Base64 válida.
            }

            await WriteUnauthorized(context);
        }

        private static async Task WriteUnauthorized(HttpContext context)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Unauthorized");
        }
    }

    public static class  BasicAuthExtensions
    {
        public static IApplicationBuilder UseBasicAuth(this IApplicationBuilder app) { 
            return app.UseMiddleware<BasicAuthMiddleware>();
        }
    }
}
