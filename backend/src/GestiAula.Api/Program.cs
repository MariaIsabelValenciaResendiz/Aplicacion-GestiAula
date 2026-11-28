using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

const string PoliticaFrontend = "PoliticaFrontend";

var opcionesJwt = builder.Configuration
    .GetSection(GestiAula.Infrastructure.Services.OpcionesJwt.Seccion)
    .Get<GestiAula.Infrastructure.Services.OpcionesJwt>()
    ?? throw new InvalidOperationException("Falta la sección Jwt en la configuración.");

if (opcionesJwt.Clave.Length < 32)
{
    throw new InvalidOperationException(
        "La clave Jwt:Clave debe tener al menos 32 caracteres. Guárdala con user-secrets.");
}

// Servicios: todo lque se registra va antes de builder.Build()

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter()));

builder.Services.AddOpenApi();

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(GestiAula.Application.AssemblyReference.Assembly);
    cfg.AddOpenBehavior(typeof(GestiAula.Application.Common.Behaviors.ValidationBehavior<,>));
});

foreach (var validador in FluentValidation.AssemblyScanner.FindValidatorsInAssembly(
    GestiAula.Application.AssemblyReference.Assembly))
{
    builder.Services.AddScoped(validador.InterfaceType, validador.ValidatorType);
}

builder.Services.AddSingleton<GestiAula.Application.Common.Interfaces.IDbConnectionFactory>(
    new GestiAula.Infrastructure.Persistence.MySqlConnectionFactory(
        builder.Configuration.GetConnectionString("GestiAula")
            ?? throw new InvalidOperationException("Falta la cadena de conexión GestiAula.")));

builder.Services.AddSingleton<GestiAula.Application.Common.Interfaces.IPasswordHasher,
    GestiAula.Infrastructure.Services.BCryptPasswordHasher>();

builder.Services.AddScoped<GestiAula.Application.Common.Interfaces.IAuthRepository,
    GestiAula.Infrastructure.Repositories.AuthRepository>();

// Registrar alumno + tutor
builder.Services.AddScoped<GestiAula.Application.Common.Interfaces.IAlumnoRepository,
    GestiAula.Infrastructure.Repositories.AlumnoRepository>();
builder.Services.AddScoped<GestiAula.Application.Common.Interfaces.IGrupoRepository,
    GestiAula.Infrastructure.Repositories.GrupoRepository>();

// Vista del tutor
builder.Services.AddScoped<GestiAula.Application.Common.Interfaces.ITutorRepository,
    GestiAula.Infrastructure.Repositories.TutorRepository>();

// Módulo del Profesor
builder.Services.AddScoped<GestiAula.Application.Common.Interfaces.IAsignaturaRepository,
    GestiAula.Infrastructure.Repositories.AsignaturaRepository>();
builder.Services.AddScoped<GestiAula.Application.Common.Interfaces.ITrabajoRepository,
    GestiAula.Infrastructure.Repositories.TrabajoRepository>();
builder.Services.AddScoped<GestiAula.Application.Common.Interfaces.IAsistenciaRepository,
    GestiAula.Infrastructure.Repositories.AsistenciaRepository>();
builder.Services.AddScoped<GestiAula.Application.Common.Interfaces.IMatriculaRepository,
    GestiAula.Infrastructure.Repositories.MatriculaRepository>();
builder.Services.AddScoped<GestiAula.Application.Common.Interfaces.ICalificacionesRepository,
    GestiAula.Infrastructure.Repositories.CalificacionesRepository>();

// Docentes (Director)
builder.Services.AddScoped<GestiAula.Application.Common.Interfaces.IDocenteRepository,
    GestiAula.Infrastructure.Repositories.DocenteRepository>();

// Ciclos escolares (Director)
builder.Services.AddScoped<GestiAula.Application.Common.Interfaces.ICicloRepository,
    GestiAula.Infrastructure.Repositories.CicloRepository>();

builder.Services.AddScoped<GestiAula.Application.Common.Interfaces.IGrupoCicloRepository,
    GestiAula.Infrastructure.Repositories.GrupoCicloRepository>();

// Búsqueda de alumnos (Director)
builder.Services.AddScoped<GestiAula.Application.Common.Interfaces.IBusquedaAlumnoRepository,
    GestiAula.Infrastructure.Repositories.BusquedaAlumnoRepository>();

// Información de grupos (Director)
builder.Services.AddScoped<GestiAula.Application.Common.Interfaces.IInformacionGrupoRepository,
    GestiAula.Infrastructure.Repositories.InformacionGrupoRepository>();

builder.Services.AddInfrastructure(
    builder.Configuration.GetConnectionString("GestiAula")
        ?? throw new InvalidOperationException("Falta la cadena de conexión GestiAula."),
    opcionesJwt);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = opcionesJwt.Emisor,
            ValidateAudience = true,
            ValidAudience = opcionesJwt.Audiencia,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(opcionesJwt.Clave)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build());

var origenesPermitidos = builder.Configuration.GetSection("Cors:Origenes").Get<string[]>()
    ?? new[] { "http://localhost:4200" };

builder.Services.AddCors(options =>
{
    options.AddPolicy(PoliticaFrontend, policy =>
        policy.WithOrigins(origenesPermitidos)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<GestiAula.Application.Common.Interfaces.IUsuarioActual, GestiAula.Api.Services.UsuarioActual>();

var app = builder.Build();

// Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors(PoliticaFrontend);

app.UseMiddleware<GestiAula.Api.Middleware.ManejadorExcepcionesMiddleware>();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();