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
    [Column("codigo")]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    [Column("descripcion_estado")]
    public string DescripcionEstado { get; set; } = string.Empty;

    [MaxLength(500)]
    [Column("detalle_estado")]
    public string? DetalleEstado { get; set; }

    [Column("es_estado_final")]
    public int EsEstadoFinal { get; set; }

    [Column("estado")]
    public int Estado { get; set; }

    [Column("orden")]
    public int? Orden { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [MaxLength(50)]
    [Column("created_by")]
    public string? CreatedBy { get; set; }
}
