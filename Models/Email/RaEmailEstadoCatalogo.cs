using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Email;

[Table("ra_email_estado_catalogo")]
public sealed class RaEmailEstadoCatalogo
{
    [Key]
    [Column("id_email_estado_catalogo")]
    public int IdEmailEstadoCatalogo { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("codigo_estado")]
    public string CodigoEstado { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    [Column("nombre_estado")]
    public string NombreEstado { get; set; } = string.Empty;

    [Column("es_estado_final")]
    public bool EsEstadoFinal { get; set; }

    [Column("activo")]
    public bool Activo { get; set; }
}
