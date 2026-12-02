using System.Text;
using System.Reflection;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OmniReserve.Api.Middlewares;
using OmniReserve.Application;
using OmniReserve.Infrastructure;
using OmniReserve.Infrastructure.Security;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;
using Serilog.Formatting.Compact;

// 1. Inicialización temprana de Serilog con formato JSON compacto
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(new RenderedCompactJsonFormatter())
    .CreateLogger();

try
{
    Log.Information("Iniciando la aplicación web OmniReserve...");

    var builder = WebApplication.CreateBuilder(args);

    // Reemplazar el logger por defecto de ASP.NET Core por Serilog
    builder.Host.UseSerilog();

    // 2. Servicios base del API, documentación XML y Swagger con soporte Bearer JWT
    builder.Services.AddControllers();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "OmniReserve API",
            Version = "v1",
            Description = "API del Hotel OmniReserve para la gestión de habitaciones y reservas."
        });

        var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

        // Definición de seguridad (botón Authorize en Swagger UI)
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Ingresa el token JWT así: Bearer {tu_token}"
        });

        // Requisito global para adjuntar el token automáticamente en las peticiones
        options.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    });

    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = builder.Configuration.GetConnectionString("RedisConnection");
        // Opcional: prefijo para las llaves, muy útil si varios microservicios usan el mismo Redis
        options.InstanceName = "OmniReserve_";
    });

    builder.Services.AddRateLimiter(options =>
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

        options.AddFixedWindowLimiter("GlobalLimit", opt =>
        {
            opt.PermitLimit = 100;
            opt.Window = TimeSpan.FromMinutes(1);
            opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            opt.QueueLimit = 0;
        });

        options.AddFixedWindowLimiter("AuthLimit", opt =>
        {
            opt.PermitLimit = 3;
            opt.Window = TimeSpan.FromSeconds(30);
            opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            opt.QueueLimit = 0;
        });
    });

    // 3. Registro de capas (Clean Architecture)
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    // 4. Configuración fuertemente tipada y autenticación JWT
    var jwtSettings = builder.Configuration
        .GetSection(JwtSettings.SectionName)
        .Get<JwtSettings>()
        ?? throw new InvalidOperationException($"Falta la sección '{JwtSettings.SectionName}' en la configuración.");

    if (string.IsNullOrWhiteSpace(jwtSettings.Secret))
    {
        throw new InvalidOperationException($"Falta '{JwtSettings.SectionName}:Secret' en la configuración.");
    }

    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidateAudience = true,
                ValidAudience = jwtSettings.Audience,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret))
            };
        });

    var pgConnectionString = builder.Configuration.GetConnectionString("OmniReserveDb");
    var redisConnectionString = builder.Configuration.GetConnectionString("RedisConnection");

    builder.Services.AddHealthChecks()
        .AddNpgSql(
            connectionString: pgConnectionString!,
            name: "OmniReserve_Postgres",
            tags: new[] { "database", "sql" })
        .AddRedis(
            redisConnectionString: redisConnectionString!,
            name: "OmniReserve_Redis",
            tags: new[] { "cache", "redis" });

    builder.Services.AddAuthorization();

    var app = builder.Build();

    // 5. Pipeline HTTP (el orden de middlewares es estricto)
    app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

    app.UseSerilogRequestLogging();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();

    // Rate Limiter antes de autenticación/autorización y endpoints
    app.UseRateLimiter();

    app.UseAuthentication(); // Siempre antes de UseAuthorization()
    app.UseAuthorization();

    app.MapControllers();

    app.MapHealthChecks("/health", new HealthCheckOptions
    {
        ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
    });

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Terminación inesperada del host de la aplicación OmniReserve.");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program { }