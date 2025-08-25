using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AstrofotografiaAPI.Dominio.Entidades;

public class AstroImagem
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; } = default!;

    [Required]
    [StringLength(30)]
    public string Nome { get; set; } = default!;

    [StringLength(255)]
    public string Descricao { get; set; } = default!;

    [StringLength(10)]
    public string Constelacao { get; set; } = default!;
    public DateTime DataCaptura { get; set; } = default!;
    public DateTime DataRegistro { get; set; } = DateTime.UtcNow;
}