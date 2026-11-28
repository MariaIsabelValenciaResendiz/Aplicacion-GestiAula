namespace GestiAula.Domain.Entities;

/// <summary>
/// Representa una fila de la tabla `alumno`.
/// Es una entidad: solo guarda datos, no tiene lógica.
/// Vive en Domain, la capa que no depende de ninguna otra.
/// </summary>
public class Alumno
{
    // Llave primaria interna (columna idAlumno). La genera MySQL con AUTO_INCREMENT.
    // Las demás tablas se relacionan con este identificador, no con el expediente.
    public int IdAlumno { get; set; }

    // Columna expediente: texto de máximo 10 caracteres y único.
    // Lo genera el sistema (año de ingreso + consecutivo, por ejemplo 20260001);
    // nunca se escribe a mano.
    public string Expediente { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    // Apellido paterno (columna apellido1) y materno (columna apellido2), máximo 25 caracteres.
    public string Apellido1 { get; set; } = string.Empty;
    public string Apellido2 { get; set; } = string.Empty;

    // Columna curp (máximo 20 caracteres). No se puede repetir entre alumnos.
    public string Curp { get; set; } = string.Empty;

    public string Direccion { get; set; } = string.Empty;

    // Columna fec_nac. Es DateTime, pero solo importa la fecha, no la hora.
    public DateTime FechaNacimiento { get; set; }

    // Columna idGrupo2: llave foránea hacia la tabla grupo.
    public int IdGrupo { get; set; }

    // Columna idTutor2: llave foránea hacia la tabla tutor.
    // Es obligatoria: todo alumno se inscribe con su tutor.
    public int IdTutor { get; set; }
}