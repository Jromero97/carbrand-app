# CarBrand API

Prueba técnica: API REST para la gestión de marcas de autos (CRUD), construida en .NET 10 siguiendo los principios de Clean Architecture, con PostgreSQL como base de datos vía EF Core.

## Stack técnico

- .NET 10 / ASP.NET Core Web API
- Entity Framework Core 10 + Npgsql (PostgreSQL)
- xUnit, Moq y EF Core InMemory para tests
- Docker / Docker Compose
- GitHub Actions (CI)

## Arquitectura

El proyecto está organizado en capas, con las dependencias apuntando hacia adentro (inversión de dependencias): `Api` e `Infrastructure` dependen de `Application`, y `Application` no depende de nada externo a `Domain`.

```
src/
  CarBrand.Domain          Entidad de dominio (CarBrand)
  CarBrand.Application     Puertos e interfaces (ICarBrandRepository), casos de uso (ICarBrandService), excepciones de negocio
  CarBrand.Infrastructure  DbContext, migraciones y repositorio EF Core/Npgsql — implementa los puertos de Application
  CarBrand.Api             Controllers, DTOs, manejo de excepciones y configuración de la aplicación
tests/
  CarBrand.Tests           Tests de controller, servicio y repositorio
```

**Flujo de una request:** `Controller → ICarBrandService (Application) → ICarBrandRepository (Application, implementado en Infrastructure) → EF Core → PostgreSQL`

Puntos clave del diseño:

- **Separación de contrato HTTP y dominio.** El controller nunca serializa `Domain.CarBrand` directamente: usa `CreateCarBrandRequest` / `UpdateCarBrandRequest` para escritura y `CarBrandResponse` para lectura.
- **Reglas de negocio en la capa de aplicación.** `CarBrandService` valida que el nombre de una marca sea único (case-insensitive) antes de crear o actualizar, lanzando `CarBrandNameAlreadyExistsException` si ya existe.
- **Unicidad reforzada a nivel de base de datos.** Además de la validación en `CarBrandService`, existe un índice único sobre `Name` en PostgreSQL. Si una condición de carrera hace que dos requests concurrentes pasen la validación de aplicación al mismo tiempo, `CarBrandRepository` captura la violación del índice y la traduce a la misma excepción de negocio, de forma que el cliente siempre recibe una respuesta `409 Conflict` consistente.
- **Manejo global de excepciones.** Un `IExceptionHandler` centralizado (`GlobalExceptionHandler`) traduce cualquier excepción no controlada a una respuesta `ProblemDetails` (`application/problem+json`): `CarBrandNameAlreadyExistsException` → `409 Conflict`, cualquier otra excepción → `500 Internal Server Error`.
- **Paginación.** `GET /api/CarBrand` soporta `page` y `pageSize`, resueltos de extremo a extremo mediante `PagedResult<T>` (Application) y expuestos como `PagedResponse<CarBrandResponse>` (Api).

## Cómo ejecutar el proyecto

### Opción A: Docker Compose (recomendada)

Requiere Docker. Levanta la API y PostgreSQL juntos, y aplica las migraciones automáticamente al iniciar.

```bash
docker compose up --build
```

La API queda disponible en `http://localhost:8080`.

### Opción B: local con .NET SDK

Requiere [.NET 10 SDK](https://dotnet.microsoft.com/download) y una instancia de PostgreSQL accesible (puede levantarse solo la base con `docker compose up db`).

```bash
dotnet restore
dotnet run --project src/CarBrand.Api
```

La cadena de conexión por defecto (`appsettings.json` / `appsettings.Development.json`) apunta a `Host=localhost;Port=5432;Database=carbrands;Username=postgres;Password=postgres`.

## Endpoints

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET    | `/api/CarBrand?page=&pageSize=` | Lista las marcas paginadas (`page` ≥ 1, `1 ≤ pageSize ≤ 100`; defaults `page=1`, `pageSize=10`) |
| GET    | `/api/CarBrand/{id}` | Obtiene una marca por id |
| POST   | `/api/CarBrand` | Crea una nueva marca |
| PUT    | `/api/CarBrand/{id}` | Actualiza una marca existente |
| DELETE | `/api/CarBrand/{id}` | Elimina una marca |

Respuestas de error usan el formato [`ProblemDetails`](https://www.rfc-editor.org/rfc/rfc9457) (`400` validación, `404` no encontrado, `409` nombre duplicado, `500` error inesperado).

En entorno de desarrollo, el esquema OpenAPI está disponible en `/openapi/v1.json`. Ejemplos de request en `src/CarBrand.Api/CarBrand.Api.http`.

## Tests

```bash
dotnet test
```

30 tests cubriendo:
- **Controller** (`ICarBrandService` mockeado con Moq): casos felices de cada endpoint, 404, validación de modelo inválida y query params de paginación inválidos.
- **Servicio de aplicación** (`ICarBrandRepository` mockeado): regla de unicidad de nombre al crear/actualizar, delegación de la paginación.
- **Repositorio** (EF Core InMemory): CRUD completo, `ExistsByNameAsync` y paginación (página completa vs. parcial, `TotalCount`).
- **`GlobalExceptionHandler`**: `ProblemDetails` devuelto para excepciones esperadas (409) e inesperadas (500).

## CI

`.github/workflows/ci.yml` corre en cada push/PR a `main`: restaura dependencias, compila en `Release` y ejecuta `dotnet test`.

## Deploy

La imagen se construye desde `src/CarBrand.Api/Dockerfile`, lista para desplegarse en cualquier plataforma con soporte de contenedores:

- **Railway / Render / Fly.io** — deploy directo desde el Dockerfile, con PostgreSQL administrado incluido. Recomendado para una demo rápida.
- **Azure App Service / Container Apps** + Azure Database for PostgreSQL — alternativa natural dado el stack .NET.
