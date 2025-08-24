using AstrofotografiaAPI.Dominio.Entidades;
using AstrofotografiaAPI.Dominio.Interfaces;
using AstrofotografiaAPI.DTOs;
using AstrofotografiaAPI.Infraestrutura.Db;

namespace AstrofotografiaAPI.Dominio.Servicos;

public class AdministradorServico : IAdministradorServico
{
    private readonly DbContexto _contexto;
    public AdministradorServico(DbContexto contexto)
    {
        _contexto = contexto;
    }
    public Administrador? Login(LoginDTO loginDTO)
    {
        var adm = _contexto.Administradores.Where(a => a.Email == loginDTO.Email && a.Senha == loginDTO.Senha).FirstOrDefault();
        return adm; 
    }
}