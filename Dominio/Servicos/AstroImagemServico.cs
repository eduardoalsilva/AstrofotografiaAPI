using AstrofotografiaAPI.Dominio.Entidades;
using AstrofotografiaAPI.Dominio.Interfaces;
using AstrofotografiaAPI.DTOs;
using AstrofotografiaAPI.Infraestrutura.Db;
using Microsoft.EntityFrameworkCore;

namespace AstrofotografiaAPI.Dominio.Servicos;

public class AstroImagemServico : IAstroImagemServico
{
    private readonly DbContexto _contexto;
    public AstroImagemServico(DbContexto contexto)
    {
        _contexto = contexto;
    }

    public void Apagar(AstroImagem astroImagem)
    {
        _contexto.Remove(astroImagem);
        _contexto.SaveChanges();
    }

    public void Atualizar(AstroImagem astroImagem)
    {
        _contexto.Update(astroImagem);
        _contexto.SaveChanges();
    }

    public AstroImagem? BuscaPorId(int id)
    {
        return _contexto.Astroimagens.Where(a => a.Id == id).FirstOrDefault();
    }

    public void Incluir(AstroImagem astroImagem)
    {
        _contexto.Astroimagens.Add(astroImagem);
    }

    public List<AstroImagem> Todos(int pagina = 1, string? nome = null, string? constelacao = null)
    {
        var query = _contexto.Astroimagens.AsQueryable();
        if (!string.IsNullOrEmpty(nome))
        {
            query = query.Where(a => EF.Functions.Like(a.Nome.ToLower(), $"%{nome.ToLower()}%"));
        }

        int itensPorPagina = 10;

        query = query.Skip((pagina - 1) * itensPorPagina).Take(itensPorPagina);

        return query.ToList();
    }
}