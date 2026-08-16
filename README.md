# Multitenant Project in .NET Core

I found this great test online and decided to solve it (yes I speak spanish and the test was on that language)

Crear un proyecto en .NET Core con Clean Architecture y soporte multitenant basado en el path de URL, utilizando dos bases de datos (una para organizaciones y usuarios y otra para productos de cada organización) implica seguir varios pasos clave. A continuación, se
describen los pasos necesarios para lograr este objetivo:  

1) Configuración del Proyecto y Estructura de Carpetas:  

    - Crear un nuevo proyecto de .NET Core usando la plantilla de Clean Architecture.    

    - Organizar la estructura del proyecto siguiendo los principios de Clean Architecture, separando en capas como Dominio, Aplicación, Infraestructura y API.  

2) Base de Datos:  

    - Configurar las conexiones a dos bases de datos en el archivo de configuración, una para Organizaciones y Usuarios y otra para productos por organización.  

    - Utilizar Entity Framework Core o Dapper para acceder a las bases de datos.  

    - Crear modelos de datos para Organizaciones, Usuarios y Productos.  

3) Implementar Multitenant basado en Path de URL:  

    - Crear un middleware personalizado que identifique el tenant (organización) basado en el path de la URL.  

    - Utilizar esta información para establecer la conexión con la base de datos correspondiente para cada organización.  

4) Autenticación y Autorización:  

    - Implementar un sistema de autenticación basado en JWT para los usuarios.  

    - Crear controladores y servicios para gestionar el inicio de sesión y la emisión de tokens JWT asociados al tenant.  

5) Migraciones y Módulo de Base de Datos:  

    - Crear migraciones para las bases de datos de Organizaciones/Usuarios y para cada base de datos de productos por organización.  

    - Establecer scripts de migraciones que puedan ejecutarse automáticamente cuando se crea una nueva organización.  

6) Asociar Usuarios con Organizaciones:  

    - Asociar a cada usuario con una organización al registrarse o durante el proceso de creación del usuario.  

7) Manejo de Migraciones por Organización:  

    - Establecer un proceso que se ejecute cuando se crea una nueva organización para aplicar las migraciones correspondientes en su base de datos de productos.  

8) Operaciones CRUD para Productos:  

    - Implementar operaciones CRUD para los productos en la capa de aplicación.  

    - Utilizar Entity Framework Core o Dapper para interactuar con la base de datos de productos de cada organización.  


El diagrama es referencial, pero se requiere que sigan la estructura de multitenant con slugTenant como path.

![](docs/multitenant_test.jpg)


## Technologies 
- .NET Core 8
- Entity Framework Core
- SQL Server
- JWT (JSON Web Tokens)
- BCrypt

## Arquitecture
- Domain
- Application
- Infrastructure
- API

The project follows Clean Architecture principles, split into 4 layers:
```
├── Domain/            # Business entities (POCO classes), no external dependencies
├── Application/        # DTOs, service interfaces, use-case logic
├── Infrastructure/     # Technical implementation: EF Core, JWT, middlewares
│   ├── Persistence/     # DbContexts (MasterDbContext, TenantDbContext)
│   ├── Security/        # JWT generation and validation (TokenService)
│   ├── Tenancy/          # Current tenant service (CurrentTenantService)
│   └── Middlewares/      # Tenant resolution middleware
└── API/                # Controllers, application configuration (Program.cs)
```

Dependency rule: inner layers (Domain) never know about or depend on outer layers (Infrastructure, API).

## Structure of DB
script is on folder script
Each organization has its own physical database, named following the pattern:

Tenant_{slugTenant}

## Steps to solve it
First I created a secure pass with BCrypt in a public API
![](docs/Password.jpg)

1. That pass I make sure to insert in table Users on my db Challengue1.
2. The user sends their credentials to POST /api/User/Login
3. The system validates the email and password (verified against the BCrypt hash) in the Master DB
4. The organizations associated with that user are looked up (through Org_Users)
5. A JWT is generated, including — among its claims — the list of slugTenant values the user belongs to
6. The token is returned to the client, who must include it in the Authorization: Bearer {token} header on every subsequent request

## Tenant resolution (Middleware)

Every HTTP request goes through a custom middleware (TenantResolutionMiddleware) that:

1. Extracts the first segment of the URL path (e.g. alphabeta from /alphabeta/Projects)
2. Excludes routes that don't belong to a specific tenant (/api, /swagger, /Users, etc.)
3. Looks up that slug in the Organizations table of the Master DB
4. If it doesn't exist, responds with 404 Not Found
5. If it exists, dynamically builds the connection string for the corresponding Tenant DB (Tenant_{slug}) and stores it in a Scoped-lifetime service (ICurrentTenantService), available only for that request

Thanks to the Scoped lifetime, each HTTP request gets its own isolated instance of the current tenant, allowing multiple users from different organizations to be served concurrently without mixing data between them.

## Dynamic connection to the Tenant database

TenantDbContext is not configured with a fixed connection string. Instead, it's registered with a function that runs on every request and builds the connection based on the tenant resolved by the middleware:

builder.Services.AddDbContext<TenantDbContext>((serviceProvider, options) =>
{
    var tenantService = serviceProvider.GetRequiredService<ICurrentTenantService>();
    options.UseSqlServer(tenantService.ConnectionString);
});

Main endpoints
Method	Route	                Description	                                                        Requires token
POST	/api/User/Login	        Authenticates the user and returns the JWT + list of tenants	    No
GET	    /{slugTenant}/Projects	    Lists the projects for the organization specified in the URL	Yes