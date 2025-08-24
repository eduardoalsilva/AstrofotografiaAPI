using AstrofotografiaAPI.Dominio.Entidades;
using AstrofotografiaAPI.DTOs;

namespace AstrofotografiaAPI.Dominio.Interfaces;

public interface IAdministradorServico
{
    Administrador? Login(LoginDTO loginDTO);
}