using GestiAula.Domain.Enums;

namespace GestiAula.Application.Common.Interfaces;

/// <summary>
/// Contrato que dice QUIÉN está haciendo la petición. Application solo necesita
/// saber su Id y su Rol; de dónde salen (el token JWT) lo resuelve otra capa.
/// Para un Tutor, el Id es el IdAlumno de su hijo.
/// </summary>
public interface IUsuarioActual
{
    int Id { get; }
    RolUsuario Rol { get; }
}
