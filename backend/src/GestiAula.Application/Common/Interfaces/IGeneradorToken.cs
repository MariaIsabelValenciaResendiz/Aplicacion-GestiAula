using GestiAula.Domain.Enums;

namespace GestiAula.Application.Common.Interfaces;

public interface IGeneradorToken
{
    string Generar(int id, string nombre, RolUsuario rol);
}