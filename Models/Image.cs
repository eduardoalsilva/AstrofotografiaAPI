namespace AstroImageApi.Models;

public class Imagem
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public DateTime DataUpload { get; set; } = DateTime.UtcNow;
    public int Ano { get; set; }  // Ex: 2023
    public string TipoObjeto { get; set; } = string.Empty;  // Ex: "Galáxia", "Nebulosa"
    public string CaminhoArquivo { get; set; } = string.Empty;  // Ex: "/imagens/galaxia.jpg"
    public int UsuarioId { get; set; }  // Simples ID de usuário
}