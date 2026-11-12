namespace GestiAula.Application.Features.ListarGruposDelProfesor;

/// <summary>
/// DTO: un grupo asignado al profesor, para llenar el selector de la pantalla.
/// </summary>
public class GrupoDto
{
    public int IdGrupo { get; set; }

    // Por ejemplo "5".
    public string Grado { get; set; } = string.Empty;

    // Por ejemplo "A".
    public string Nombre { get; set; } = string.Empty;
}