using Microsoft.EntityFrameworkCore;
using AstroImageApi.Models;

namespace AstroImageApi.Data;

public class AppDbContext : DbContext
{
    private readonly IConfiguration _configuracaoAppSettings;
    public AppDbContext(IConfiguration configuracaoAppSettings)
    {
        _configuracaoAppSettings = configuracaoAppSettings;   
    }
    public DbSet<Imagem> Imagens { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var stringConexao = _configuracaoAppSettings.GetConnectionString("SQLite")?.ToString();
            if (string.IsNullOrEmpty(stringConexao))
            {
                optionsBuilder.UseSqlite(
                    stringConexao
                );
            }
        }
    }
}