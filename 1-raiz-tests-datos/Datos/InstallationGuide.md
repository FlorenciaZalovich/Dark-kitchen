# Guía de Instalación - Dark Kitchen

## Requisitos previos
- .NET 8.0 SDK instalado
- Node.js (LTS) y npm instalados
- Angular CLI instalado: `npm install -g @angular/cli`
- SQL Server Express instalado (Windows) o Docker instalado (Mac/Linux)
- DBeaver instalado

## Configuración de base de datos

### Windows
1. Abrir DBeaver y conectarse a la instancia de SQL Server Express
2. Abrir el archivo `db-with-data.sql` (o `db-empty.sql` para base vacía) desde la carpeta `Datos/`
3. Ejecutar el script para crear y poblar la base de datos
4. Verificar que la connection string en `src/DarkKitchen.Api/appsettings.json` sea:
   ```
   Server=.\SQLEXPRESS;Database=DarkKitchenDb;Trusted_Connection=True;TrustServerCertificate=True;
   ```

### Mac/Linux
1. Correr SQL Server en Docker:
   ```
   docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=TuPassword" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
   ```
2. Abrir DBeaver y conectarse a localhost con usuario `sa` y la contraseña configurada
3. Abrir el archivo `db-with-data.sql` (o `db-empty.sql` para base vacía) desde la carpeta `Datos/`
4. Ejecutar el script para crear y poblar la base de datos
5. Verificar que la connection string en `src/DarkKitchen.Api/appsettings.json` sea:
   ```
   Server=localhost;Database=DarkKitchenDb;User Id=sa;Password=TuPassword;TrustServerCertificate=True;
   ```

## Ejecución del backend
1. Desde la carpeta raíz del proyecto (donde está el `.sln`), ejecutar:
   ```
   dotnet run --project src/DarkKitchen.Api
   ```
2. La API estará disponible en `http://localhost:5236`

## Configuración del plugin de importación
El plugin ya viene incluido en el repositorio en `src/DarkKitchen.Api/bin/Debug/net8.0/Plugins/`. No se requieren pasos adicionales — al iniciar el backend el importer "JSON Importer" estará disponible automáticamente.

## Ejecución del frontend
1. Ir a la carpeta del proyecto Angular:
   ```
   cd dark-kitchen-app
   ```
2. Instalar dependencias:
   ```
   npm install
   ```
3. Iniciar la aplicación:
   ```
   ng serve
   ```
4. La app estará disponible en `http://localhost:4200`

## Credenciales de prueba

| Rol   | Email                 | Contraseña       |
|-------|-----------------------|------------------|
| Admin | admin@darkkitchen.com | CAMBIAR_PASSWORD_ADMIN |