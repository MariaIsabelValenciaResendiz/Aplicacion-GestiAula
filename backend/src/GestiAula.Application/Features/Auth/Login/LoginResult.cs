using GestiAula.Domain.Enums;

namespace GestiAula.Application.Features.Auth.Login;

public record LoginResult(int Id, string Nombre, RolUsuario Rol, string Token);