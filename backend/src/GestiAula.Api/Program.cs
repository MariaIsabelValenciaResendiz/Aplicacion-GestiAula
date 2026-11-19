var builder = WebApplication.CreateBuilder(args);

const string PoliticaFrontend = "PoliticaFrontend";

// Servicios: todo lo que se registra va antes de builder.Build()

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


    builder.Services.AddInfrastructure(
    builder.Configuration.GetConnectionString("GestiAula")
        ?? throw new InvalidOperationException("Falta la cadena de conexión GestiAula."));

builder.Services.AddCors(options =>
{
    options.AddPolicy(PoliticaFrontend, policy =>
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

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

app.UseAuthorization();

app.MapControllers();

app.Run();