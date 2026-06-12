# Firmeza

Sistema web en ASP.NET Core Razor Pages para administrar productos, clientes y ventas de un negocio de materiales de construcción. Usa PostgreSQL, Entity Framework Core, ASP.NET Core Identity, EPPlus y QuestPDF.

## Información general

- Plataforma: ASP.NET Core Razor Pages
- API: ASP.NET Core Web API para productos, clientes, ventas y autenticación JWT
- Base de datos: PostgreSQL
- Persistencia: Entity Framework Core con migraciones
- Autenticación: ASP.NET Core Identity
- Roles: `Administrator` y `Client`
- Rol API adicional: `Cliente`
- Interfaz: Bootstrap 5 + CSS propio
- Importación y exportación: EPPlus
- Generación de PDFs: QuestPDF

## Funcionalidades

- Dashboard administrativo con métricas generales
- Gestión de productos con CRUD, búsqueda y filtrado
- Gestión de clientes con CRUD, búsqueda y validación de edad
- Gestión de ventas con alta, consulta y comprobante PDF
- Importación masiva desde Excel con normalización básica de productos, clientes y ventas
- Exportación de productos, clientes y ventas a Excel y PDF
- API RESTful con CRUD para productos, clientes y ventas
- Autenticación JWT para consumo desde otros clientes
- Envío de correos SMTP mediante Gmail
- Proyecto de pruebas unitarias `Firmeza.Tests`
- Autenticación y control de acceso por rol

## Documentación técnica

La documentación técnica y visual del proyecto está disponible en `docs/`:

- [Modelo entidad-relación](docs/modelo-entidad-relacion.md)
- [Diagrama de clases](docs/diagrama-clases.md)

## Estructura principal

- `Firmeza/Program.cs`: composición de servicios, autenticación, autorización y arranque
- `Firmeza.Api/Program.cs`: composición de la API, JWT, Swagger y controladores REST
- `Firmeza/Data/ApplicationDbContext.cs`: modelo EF Core
- `Firmeza/Data/Migrations/`: migraciones de base de datos
- `Firmeza/Pages/`: Razor Pages del panel y cuentas
- `Firmeza.Api/Controllers/`: endpoints REST de productos, clientes, ventas y auth
- `Firmeza.Api/Contracts/`: DTOs de entrada y salida de la API
- `Firmeza.Tests/`: pruebas unitarias con xUnit
- `Firmeza/Services/`: importación, exportación y generación de recibos PDF
- `Firmeza/ViewModels/`: modelos de formulario y consulta
- `docs/`: documentación técnica y diagramas
- `Firmeza/wwwroot/recibos/`: recibos PDF generados al registrar ventas

## Instalación local

1. Instalar .NET 10 SDK.
2. Instalar PostgreSQL y crear una base de datos vacía.
3. Ajustar la cadena de conexión en `Firmeza/appsettings.json`.
4. Aplicar migraciones:

```bash
dotnet ef database update --project Firmeza/Firmeza.csproj --startup-project Firmeza/Firmeza.csproj
```

5. Ejecutar la aplicación:

```bash
dotnet run --project Firmeza/Firmeza.csproj
```

## API REST

La API vive en `Firmeza.Api` y expone Swagger en modo desarrollo.

```bash
dotnet run --project Firmeza.Api/Firmeza.Api.csproj
```

Por defecto escucha en `http://localhost:5101`.

## Pruebas

Ejecutar las pruebas unitarias:

```bash
dotnet test Firmeza.Tests/Firmeza.Tests.csproj
```

## Ejecución con Docker

La imagen escucha en el puerto `8080`.

```bash
docker build -t firmeza -f Firmeza/Dockerfile .
docker run --rm -p 8080:8080 \
  -e ConnectionStrings__DefaultConnection="Host=host.docker.internal;Port=5432;Database=FirmezaDb;Username=postgres;Password=postgres" \
  firmeza
```

Si PostgreSQL corre en otro contenedor, usar la misma red de Docker y reemplazar el host de la cadena de conexión por el nombre del servicio.

## Acceso inicial

La semilla de administrador se configura en `Firmeza/appsettings.json` bajo `SeedAdmin`.

- Usuario: `admin@firmeza.local`
- Clave: `Admin123!`

El usuario con rol `Client` puede registrarse, pero no tiene acceso al panel Razor.

## Notas de despliegue

- Las tablas se crean mediante migraciones EF Core.
- El arranque ejecuta `Database.MigrateAsync()` antes de servir la aplicación.
- El panel Razor requiere autenticación y rol `Administrator`.
- Los recibos PDF se almacenan en `Firmeza/wwwroot/recibos/` y quedan disponibles para descarga desde la interfaz.
