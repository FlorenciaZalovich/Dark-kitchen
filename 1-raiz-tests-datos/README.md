# Dark Kitchen

Sistema para gestionar pedidos, productos, promociones y usuarios de una cocina sin salón (dark kitchen). Trabajo grupal desarrollado para la materia Ingeniería de Software 2 de la Universidad ORT Uruguay.

**Equipo:** Florencia Zalovich, Gastón Frydlender y Martín Stein.

## Tecnologías

- **Backend:** C# y .NET (ASP.NET Core Web API), Entity Framework Core, SQL Server
- **Frontend:** Angular (TypeScript)
- **Pruebas:** MSTest, Moq, pruebas de API con Postman
- **Metodología:** TDD y principios de clean code, con arquitectura en capas (Api, BusinessLogic, DataAccess, Domain)
- **CI:** GitHub Actions

## Estructura

```
├── src/
│   ├── DarkKitchen.Api/          # Controladores, filtros y configuración de la API
│   ├── DarkKitchen.BusinessLogic/ # Reglas de negocio
│   ├── DarkKitchen.DataAccess/    # Acceso a datos y migraciones
│   └── DarkKitchen.Domain/        # Entidades y validaciones
├── test/                          # Pruebas unitarias e integración
├── dark-kitchen-app/              # Frontend en Angular
├── Datos/                         # Scripts SQL e instalación
└── .github/workflows/             # Pipeline de CI
```

## Configuración

Antes de ejecutar el proyecto hay que definir valores que no están en el repositorio:

1. **Clave JWT:** en `src/DarkKitchen.Api/appsettings.json`, reemplazar el valor de `Jwt:Key` por una clave propia de al menos 32 caracteres. Se recomienda usar `dotnet user-secrets` en lugar de guardarla en el archivo.
2. **Contraseña del administrador:** el seed crea un usuario admin. Se define con la variable de entorno `ADMIN_PASSWORD` o desde la configuración.
3. **Cadena de conexión:** ajustar `ConnectionStrings:DarkKitchenDb` a tu instancia de SQL Server.

## Cómo ejecutarlo

1. Crear la base de datos con los scripts de `Datos/`, o aplicar las migraciones de Entity Framework.
2. Ejecutar la API: `dotnet run --project src/DarkKitchen.Api`
3. Ejecutar las pruebas: `dotnet test`
4. Para el frontend: `cd dark-kitchen-app && npm install && npm start`

## Pruebas

El proyecto incluye pruebas unitarias de la lógica de negocio y pruebas de los controladores de la API. Las colecciones de Postman con los casos de prueba están en `Datos/`.

## Notas de seguridad

Este repositorio no incluye credenciales reales. Las contraseñas de prueba que aparecen en las pruebas y en los scripts de datos son ficticias y solo sirven para el entorno local.
