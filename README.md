# Sistema de Trazabilidad de Envíos

API REST desarrollada con ASP.NET Core 10 y SQL Server para gestionar clientes, registrar envíos y realizar el seguimiento de los acontecimientos asociados a cada paquete.

El proyecto hace parte de un desarrollo académico que integra programación orientada a objetos, bases de datos relacionales, desarrollo de servicios web y estructuras de datos.

## Estado del proyecto

Actualmente se encuentra implementado y probado el CRUD de clientes. Las funcionalidades de gestión de envíos y seguimiento se encuentran pendientes de desarrollo.

## Tecnologías utilizadas

- **Lenguaje:** C#
- **Framework:** ASP.NET Core 10 Web API
- **Arquitectura:** Controladores MVC y separación por capas.
- **Acceso a datos:** ADO.NET mediante `Microsoft.Data.SqlClient`.
- **Base de datos:** Microsoft SQL Server.
- **Documentación y pruebas de API:** Swagger / OpenAPI.
- **Control de versiones:** Git y GitHub.

## Arquitectura

La aplicación está organizada en capas para separar las responsabilidades:

| Capa | Responsabilidad |
|---|---|
| Controllers | Recibir las solicitudes HTTP y devolver respuestas REST. |
| Services | Aplicar las reglas de negocio y validaciones. |
| Repositories | Acceder a SQL Server mediante ADO.NET. |
| Models | Representar las entidades del sistema. |
| DTOs | Definir los datos que recibe y devuelve la API. |
| Data | Administrar la creación de conexiones a SQL Server. |
| Exceptions | Definir las excepciones propias de la aplicación. |

También se utiliza un manejador global de excepciones para convertir los errores de la aplicación en respuestas HTTP estructuradas.

## Funcionalidades implementadas

### Gestión de clientes

- Consultar todos los clientes activos.
- Consultar un cliente por su identificador.
- Registrar clientes.
- Actualizar la información de clientes.
- Inactivar clientes mediante eliminación lógica.
- Validar identificaciones y correos electrónicos duplicados.
- Exigir al menos un medio de contacto: correo electrónico o teléfono.
- Gestionar errores de validación, recursos inexistentes y conflictos.

### Códigos HTTP utilizados

| Código | Descripción |
|---|---|
| 200 | Consulta realizada correctamente. |
| 201 | Cliente creado correctamente. |
| 204 | Actualización o inactivación realizada correctamente. |
| 400 | Error de validación o regla de negocio. |
| 404 | Cliente inexistente o inactivo. |
| 409 | Conflicto por información duplicada. |
| 500 | Error interno del servidor. |

## Estructura del repositorio

```text
ApiTrazabilidadEnvios/
│
├── ApiTrazabilidadEnvios/
│   ├── Controllers/
│   ├── Data/
│   ├── DTOs/
│   ├── Exceptions/
│   ├── Models/
│   ├── Repositories/
│   ├── Services/
│   ├── Properties/
│   ├── Program.cs
│   └── appsettings.json
│
├── database/
│   └── Scripts SQL de creación y configuración de la base de datos
│
├── .gitignore
├── README.md
└── ApiTrazabilidadEnvios.sln
```

*La estructura representa la organización general del proyecto. Los nombres y ubicaciones pueden variar según la solución.*

## Requisitos previos

Para ejecutar el proyecto se requiere:

- Visual Studio con soporte para desarrollo ASP.NET y web.
- .NET 10 SDK.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS), recomendado para administrar la base de datos.
- Git.

## Configuración del proyecto

### 1. Clonar el repositorio

```bash
git clone https://github.com/yeisongm/ApiTrazabilidadEnvios.git
```

Abrir la solución en Visual Studio.

### 2. Crear la base de datos

En SQL Server Management Studio:

1. Crear la base de datos `TrazabilidadEnvios`.
2. Abrir los scripts disponibles en la carpeta `database`.
3. Ejecutarlos respetando el orden de dependencias: tablas, relaciones y restricciones, funciones, procedimientos almacenados y datos iniciales.

### 3. Configurar la cadena de conexión

La cadena de conexión se administra mediante **User Secrets**, por lo que no se almacena en el repositorio.

Desde la terminal, dentro de la carpeta del proyecto ASP.NET Core, ejecutar:

```bash
dotnet user-secrets set "ConnectionStrings:TrazabilidadEnvios" "Server=SERVIDOR;Database=TrazabilidadEnvios;User Id=USUARIO;Password=CONTRASEÑA;TrustServerCertificate=True;"
```

Sustituir los valores por los correspondientes a la instancia local de SQL Server.

### 4. Restaurar dependencias y ejecutar

Desde la terminal, en la carpeta del proyecto:

```bash
dotnet restore
dotnet run
```

También se puede ejecutar directamente desde Visual Studio.

### 5. Abrir Swagger

Una vez iniciada la aplicación, acceder a la dirección indicada por el perfil de ejecución, agregando `/swagger` cuando Swagger esté habilitado.

Ejemplo:

```text
https://localhost:7085/swagger
```

El puerto puede variar según la configuración local de `Properties/launchSettings.json`.

## Base de datos

La base de datos `TrazabilidadEnvios` utiliza un modelo relacional que contempla, entre otras, las siguientes entidades:

- Cliente
- Dirección
- Envío
- Evento de envío
- Estado de envío
- Ubicación
- Ciudad
- Departamento
- Tipo de ubicación

El acceso a datos se realiza mediante ADO.NET, utilizando consultas parametrizadas, funciones y procedimientos almacenados de SQL Server.

## Convenciones de desarrollo

- Tablas en singular y PascalCase.
- Columnas en PascalCase.
- Clave primaria identificada mediante la columna `Id`.
- Claves foráneas identificadas mediante el nombre de la entidad seguido de `Id`.
- Funciones SQL con el prefijo `fn_`.
- Procedimientos almacenados con el prefijo `usp_`.
- Nombres de funciones y procedimientos bajo el patrón `Tipo_Entidad_Acción`.
- Separación de responsabilidades mediante las capas Controller, Service y Repository.

## Control de versiones

El proyecto utiliza Git para registrar los cambios y GitHub como repositorio remoto privado.

Antes de subir cambios, comprobar que no se incluyan contraseñas, cadenas de conexión con credenciales, archivos de respaldo ni información sensible.

---

**Proyecto académico:** Sistema de Trazabilidad de Envíos.