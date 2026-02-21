# AI-API — Backend (ASP.NET Core)

## Descripción
API REST construida con .NET 8 que expone información de estaciones de calidad del aire y una descripción generada por IA.

## Requisitos
- .NET 8 SDK
- (Opcional) Visual Studio / VS Code

## Instalación y ejecución
1. Restaurar paquetes y construir:

```bash
dotnet restore
dotnet build
```

2. Ejecutar en modo desarrollo:

```bash
dotnet run
```

Por defecto Kestrel seleccionará un puerto; también puedes forzar la URL:

```bash
dotnet run --urls "http://localhost:5000"
```

## Configuración / Secrets
La configuración principal está en `appsettings.json` bajo la sección `WaqiSettings` y `Groq`.

- `WaqiSettings:BaseUrl` — URL base del servicio WAQI
- `WaqiSettings:Token` — Token/API key de WAQI
- `Groq:ApiKey` — API key para el servicio IA (Groq)

Recomendación: no dejar claves en `appsettings.json` en producción. Puedes usar:

- Variables de entorno (ejemplo PowerShell):

```powershell
$Env:WaqiSettings__Token = 'TU_TOKEN'
$Env:Groq__ApiKey = 'TU_APIKEY'
```

- O editar `appsettings.Development.json` localmente.

### Nota importante sobre claves y push protection
He reemplazado la clave `Groq:ApiKey` que estaba en `appsettings.json` por un placeholder `REDACTED_REPLACE_WITH_ENV_VAR` para evitar que la política de seguridad del repositorio bloquee los pushes.

Por favor, configura la clave real como variable de entorno en tu entorno de desarrollo/producción:

PowerShell:

```powershell
$Env:Groq__ApiKey = 'TU_APIKEY'
```

Linux / macOS (bash):

```bash
export Groq__ApiKey='TU_APIKEY'
```

O usa el secreto/gestor de configuraciones de tu proveedor (GitHub Secrets, Azure Key Vault, etc.).

Si necesitas restaurar la clave solo en tu máquina para pruebas rápidas, edita `appsettings.Development.json` localmente pero NUNCA la agregues al repo.

## Endpoints principales
Los endpoints se exponen bajo el controlador `StationsController` (ruta base `api/stations`).

- `GET /api/stations/cities` — Lista de ciudades disponibles.
- `GET /api/stations/by-city/{city}` — Estaciones de la ciudad indicada.
- `GET /api/stations/ai/{city}` — Datos de estaciones + descripción generada por IA.

Ejemplo con curl:

```bash
curl http://localhost:5000/api/stations/cities
curl http://localhost:5000/api/stations/by-city/Bogota
curl http://localhost:5000/api/stations/ai/Bogota
```

Para ver la implementación de los endpoints, revisa el archivo `Controllers/AI_API.Controllers.cs`.

## Despliegue

1. Preparar variables de entorno/secretos en el entorno de producción.
2. Publicar la aplicación:

```bash
dotnet publish -c Release -o ./publish
```

3. Servir los archivos publicados con el servidor/host elegido (IIS, Docker, Azure, etc.).

## Notas
- Si tienes problemas con CORS al usar el frontend local, asegúrate de permitir el origen del frontend o configurar el proxy.

- Nota de UI: el frontend incluye ahora un control para mostrar/ocultar el "Análisis de IA" que acompaña a la "Escala de Calidad del Aire (AQI)". Esta opción es de presentación — las llamadas al endpoint `GET /api/stations/ai/{city}` siguen realizándose cuando se selecciona una ciudad.
