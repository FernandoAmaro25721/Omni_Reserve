# OmniReserve - Actividad 9: DbContext y RoomConfiguration con Fluent API

- Tarea 9: Configuraci�n de persistencia para User y Reservation con Fluent API.

- Actividad 10: Migraci�n del proyecto de SQL Server a PostgreSQL utilizando Entity Framework Core y .NET 10.0.

- Tarea 10: Optimizaci�n de contratos y limpieza de m�todos de persistencia.

- Actividad 11: B�squeda segura de habitaciones mediante traducci�n nativa LINQ.

- Tarea 11: Integraci�n de consultas con SQL crudo parametrizado mediante FromSql.

- Actividad 12: Configuraci�n de restricciones de borrado y mapeo relacional en Fluent API.

- Actividad 12: Configuraci�n de restricciones de borrado y mapeo relacional en Fluent API.

- Tarea 12: Aplicaci�n de migraciones y restricciones de integridad referencial.

- Actividad 13: Implementaci�n del repositorio de reservaciones y carga ansiosa (Eager Loading).

- Tarea 13: Implementaci�n de CQRS Query Handler y consumo seguro de propiedades de navegaci�n.

- Actividad 14: Introducci�n del Value Object EmailAddress para validaci�n estricta de dominio.

- Actividad 14: Integraci�n de Value Object EmailAddress con mapeo bidireccional en EF Core.

- Tarea 14: Integraci�n de Value Object EmailAddress con mapeo bidireccional en EF Core.

### Actividad 15 - Prevención de Double-Booking en Repositorio
- **Corrección / Rendimiento:** Se implementa `IsRoomAvailableAsync` evaluando el solapamiento de fechas directamente en base de datos mediante `AnyAsync` (`StartDate < end && EndDate > start`), evitando traer registros a memoria con `.ToList()` o `.AsEnumerable()`.
- **Criterio de fechas:** Se utiliza `<` y `>` para el cruce de rangos; si el negocio requiere días completamente distintos sin reservas el mismo día, puede ajustarse a `<=` y `>=`.

- Tarea 15: Aplicación de regla de negocio en CreateReservationCommandHandler validando disponibilidad antes de AddAsync y propagando excepciones sin tragarlas en el Handler.

- Actividad 16: Abstracción IPasswordHasher en Aplicación, implementación BCryptPasswordHasher en Infraestructura y refuerzo de PasswordHash en la entidad User.

- Tarea 16: Hashing de contraseña en CreateUserCommandHandler mediante IPasswordHasher antes de instanciar la entidad User.

- Actividad 17: Implementación de IJwtProvider y JwtProvider con IOptions<JwtSettings> sin exponer secretos ni datos sensibles en los claims.

- Tarea 17: Implementación de LoginUserCommandHandler orquestando búsqueda por correo, verificación con IPasswordHasher y generación de JWT con errores genéricos.

- Actividad 18: Configuración del esquema JwtBearer en el API con validación de emisor, audiencia, expiración y firma, respetando el orden UseAuthentication(), antes de UseAuthorization().

- Tarea 18: Verificación y consolidación del esquema JwtBearer con JwtSettings, TokenValidationParameters y orden UseAuthentication() antes de UseAuthorization() en el API.

- Actividad 19: Definición de constantes de roles (Roles.Client / Roles.Admin), rol por defecto Client en User con PromoteToAdmin() e inclusión de ClaimTypes.Role en JwtProvider.

- Tarea 19: Implementación de GetAllReservationsQuery y GetAllReservationsQueryHandler, y exposición del endpoint GET /api/reservations/all protegido con [Authorize(Roles = Roles.Admin)] para control de acceso RBAC (403 Forbidden en roles no autorizados).

- Actividad 20: Configuración del contenedor Redis (redis:alpine en puerto 6379) mediante Docker Compose, cadena RedisConnection en appsettings.json e integración de IDistributedCache con AddStackExchangeRedisCache.

- Tarea 20: Implementación de caché en GetAllRoomsQueryHandler mediante IDistributedCache con patrón Cache-Aside (llave rooms_catalog, consulta a IRoomRepository.GetAllAsync en miss y expiración de 5 minutos con AbsoluteExpirationRelativeToNow).

- Actividad 21: Configuración de Rate Limiting global con política Fixed Window (`GlobalLimit`, 100 peticiones por minuto, `QueueLimit = 0` y respuesta HTTP 429) mediante `app.UseRateLimiter()` aplicado en `RoomsController`.

- Tarea 21: Política de Rate Limiting anti-fuerza bruta (`AuthLimit`, máximo 3 intentos cada 30 segundos y `QueueLimit = 0`) aplicada al endpoint de inicio de sesión en `UsersController` junto a `GlobalLimit`.

- Actividad 22: Pruebas de integración con xUnit y `WebApplicationFactory<Program>` (`RoomsControllerTests`) verificando respuesta `200 OK` en `GET /api/rooms` y exponiendo `public partial class Program` en `Program.cs`.

- Tarea 22: Pruebas de integración para casos de error (HTTP 404 NotFound y HTTP 400 BadRequest) en `RoomsControllerTests` usando `WebApplicationFactory<Program>`, `Encoding.UTF8` y `application/json`.

- Actividad 23: Aislamiento de base de datos en pruebas de integración mediante `OmniReserveWebApplicationFactory` reemplazando `DbContextOptions<ApplicationDbContext>` por EF Core InMemory con nombre único (`Guid`).

- Tarea 23: Prueba de integración `POST /api/rooms` (`CreateRoom_ReturnsCreatedResponse`) validando `201 Created` y `Location` sobre `OmniReserveWebApplicationFactory` sin afectar la base de datos física.

- **Actividad 24 (Unit Testing — Sad Path):** Se añadieron pruebas unitarias de validación negativa con xUnit y NSubstitute para asegurar que `CreateReservationCommandHandler` lance excepción y no persista registros cuando la habitación no está disponible.

- Actividad 25: Prueba de integración `POST /api/rooms` (`CreateRoom_ReturnsCreatedResponse`) validando `201 Created` y `Location` sobre `OmniReserveWebApplicationFactory` sin afectar la base de datos física.

- **Actividad 25 (Swagger + JWT):** Se configuró `AddSecurityDefinition` y `AddSecurityRequirement` en Swagger UI para enviar el header `Authorization: Bearer <token>` en las pruebas de endpoints protegidos.

- **Actividad 26 (Docker Multi-Proyecto):** Se creó el `Dockerfile` en la raíz con etapas `base`, `build`, `publish` y `final` sobre .NET 10, junto con `.dockerignore` para evitar copiar `bin/` y `obj/` al contexto de compilación.

- **Tarea 26 (Docker Compose):** Se configuró `docker-compose.yml` con los servicios `db`, `redis` y `api`, sobrescribiendo las cadenas de conexión mediante variables de entorno con doble guion bajo (`__`) y apuntando a los nombres de servicio en lugar de `localhost`.

- **Actividad 27 (GitHub Actions CI):** Se configuró el workflow `.github/workflows/ci.yml` para restaurar dependencias, compilar en `Release` y ejecutar pruebas en .NET 10 ante pushes y pull requests a `main`.

- **Tarea 27 (CD a GHCR):** Se extendió el workflow de GitHub Actions con el job `docker-publish` (`needs: build-and-test`, `packages: write`) para compilar el `Dockerfile` y publicar la imagen en `ghcr.io` usando tags en minúsculas.

- **Actividad 28 (HealthChecks):** Se configuró el endpoint `/health` con `UIResponseWriter.WriteHealthCheckUIResponse` evaluando PostgreSQL (`AddNpgSql`) y Redis (`AddRedis`) para reportar estado de salud y HTTP 503 ante fallos.

- **Tarea 28 (Serilog Structured Logging):** Se configuró Serilog con `RenderedCompactJsonFormatter` desde el inicio del proceso, `builder.Host.UseSerilog()`, `UseSerilogRequestLogging()` y `Log.CloseAndFlush()` en un bloque `try / catch / finally` para capturar errores críticos de arranque en JSON estructurado.