using AstrofotografiaAPI.Dominio.Entidades;
using AstrofotografiaAPI.DTOs;

namespace AstrofotografiaAPI.Dominio.Interfaces;

public interface IAstroImagemServico
{
    List<AstroImagem> Todos(int pagina = 1, string? nome = null, string? constelacao = null);
    AstroImagem? BuscaPorId(int id);
    void Incluir(AstroImagem astroImagem);
    void Atualizar(AstroImagem astroImagem);
    void Apagar(AstroImagem astroImagem);


}