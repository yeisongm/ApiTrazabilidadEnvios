using ApiTrazabilidadEnvios.Data;
using ApiTrazabilidadEnvios.Exceptions;
using ApiTrazabilidadEnvios.Middlewares;
using ApiTrazabilidadEnvios.Repositories;
using ApiTrazabilidadEnvios.Services;
using Microsoft.OpenApi;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddLogging();
builder.Services.AddTransient<ILoggingService, LoggingService>();
builder.Services.AddControllers();

// Singleton porque nuestra fábrica solamente conserva la cadena de conexión, que no cambia durante la ejecución de la aplicación.
builder.Services.AddSingleton<SqlConnectionFactory>();

// Clientes
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<IClienteService, ClienteService>();

// Direcciones
builder.Services.AddScoped<IDireccionRepository, DireccionRepository>();
builder.Services.AddScoped<IDireccionService, DireccionService>();

// Ubicaciones
builder.Services.AddScoped<IUbicacionRepository, UbicacionRepository>();
builder.Services.AddScoped<IUbicacionService, UbicacionService>();

builder.Services.AddSingleton<INumeroGuiaGenerator, NumeroGuiaGenerator>();

// Envíos
builder.Services.AddScoped<IEnvioRepository, EnvioRepository>();
builder.Services.AddScoped<IEnvioService, EnvioService>();

// Eventos de Envío
builder.Services.AddScoped<IEventoEnvioRepository, EventoEnvioRepository>();
builder.Services.AddScoped<IEventoEnvioService, EventoEnvioService>();

// Estados de envío
builder.Services.AddScoped<IEstadoEnvioRepository, EstadoEnvioRepository>();
builder.Services.AddScoped<IEstadoEnvioService, EstadoEnvioService>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddSwaggerGen(options =>
{
    // Información de la API
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Api de Trazabilidad de Envios",
        Version = "v1",
        Description = "Esta Api permite gestionar la trazabilidad de envios a nivel municipal y departamental.",
        Contact = new OpenApiContact
        {
            Name = "Estudiantes INCCA",
            Email = "estudiantes@incca.edu.co"
        }
    });

    // Incluir comentarios XML para la documentación de Swagger
    string xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    string xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);

    // Configuración de autenticación básica
    options.AddSecurityDefinition("BasicAuth", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "basic",
        In = ParameterLocation.Header,
        Description = "Autenticación básica para acceder a la API"
    });

    // Requerir autenticación básica para todos los endpoints
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement()
    {
        [new OpenApiSecuritySchemeReference("BasicAuth", document)] = []
    });

});

string MyAllowOrigins = "MyAllowOrigins";

builder.Services.AddCors(opstions =>
{
    opstions.AddPolicy(name: MyAllowOrigins,
        p =>
        {
            p.AllowAnyHeader();
            //p.AllowAnyOrigin();
            //p.WithOrigins("");
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(MyAllowOrigins);

app.UseExceptionHandler();
app.UseHttpsRedirection();

//app.UseBasicAuth();

app.UseAuthorization();

// Custom Middlewards
app.UseRequestLogging();

app.MapControllers();

app.Run();
