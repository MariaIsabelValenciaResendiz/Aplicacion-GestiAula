var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<GestiAula.Application.Common.Interfaces.IDbConnectionFactory>(
    new GestiAula.Infrastructure.Persistence.MySqlConnectionFactory(
        builder.Configuration.GetConnectionString("GestiAula")
            ?? throw new InvalidOperationException("Falta la cadena de conexión GestiAula.")));

var app = builder.Build();
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(GestiAula.Application.AssemblyReference.Assembly));

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
