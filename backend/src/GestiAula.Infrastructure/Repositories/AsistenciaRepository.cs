using GestiAula.Application.Common.Interfaces;
using GestiAula.Domain.Entities;
using GestiAula.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GestiAula.Infrastructure.Repositories;

/// <summary>Implementación (con Entity Framework) del contrato IAsistenciaRepository.</summary>
public class AsistenciaRepository : IAsistenciaRepository
{
    private readonly GestiAulaDbContext _db;

    // El DbContext lo entrega .NET (inyección de dependencias).
    public AsistenciaRepository(GestiAulaDbContext db)
    {
        _db = db;
    }

    public async Task GuardarAsync(DateTime fecha, IReadOnlyCollection<Asistencia> registros, CancellationToken ct)
    {
        var dia = fecha.Date;
        var ids = registros.Select(r => r.IdAlumno).ToList();

        // Registros que ya existían ese día para esos alumnos (se cargan con seguimiento para poder actualizarlos).
        var existentes = await _db.Asistencias
            .Where(a => a.Fecha == dia && ids.Contains(a.IdAlumno))
            .ToListAsync(ct);

        foreach (var nuevo in registros)
        {
            var actual = existentes.FirstOrDefault(e => e.IdAlumno == nuevo.IdAlumno);
            if (actual is null)
                _db.Asistencias.Add(nuevo);          // primer pase de lista del día: se crea
            else
                actual.Estado = nuevo.Estado;        // ya había registro: solo cambia el estado
        }

        // Una sola transacción para todo el grupo.
        await _db.SaveChangesAsync(ct);
    }
}
