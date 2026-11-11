var builder = WebApplication.CreateBuilder(args);

// Servicios: todo lo que se registra va antes de builder.Build()
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(GestiAula.Application.AssemblyReference.Assembly));

builder.Services.AddSingleton<GestiAula.Application.Common.Interfaces.IDbConnectionFactory>(
    new GestiAula.Infrastructure.Persistence.MySqlConnectionFactory(
        builder.Configuration.GetConnectionString("GestiAula")
            ?? throw new InvalidOperationException("Falta la cadena de conexión GestiAula.")));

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

app.UseAuthorization();

app.MapControllers();

app.Run();