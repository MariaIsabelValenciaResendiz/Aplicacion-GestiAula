namespace GestiAula.Domain.Entities;

/// <summary>
/// Representa una fila de la tabla `cuenta_tutor`: la cuenta de acceso del Tutor.
/// El usuario del tutor es el expediente de su hijo (alumno.expediente).
/// El tutor se obtiene a partir de alumno.idTutor2, por eso aquí no se guarda.
/// </summary>
public class CuentaTutor
{
    // Llave primaria (columna idCuentaTutor). La genera MySQL con AUTO_INCREMENT.
    public int IdCuentaTutor { get; set; }

    // Columna idAlumno5: llave foránea hacia alumno. Es única:
    // cada alumno tiene una sola cuenta. Un tutor con dos hijos usa dos cuentas.
    public int IdAlumno { get; set; }

    // Columna `contraseña` (con ñ): hash BCrypt, nunca la contraseña en texto plano.
    // No se devuelve en la API ni se escribe en logs.
    public string PasswordHash { get; set; } = string.Empty;
}