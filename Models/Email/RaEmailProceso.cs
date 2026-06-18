using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Email;

[Table("ra_email_proceso")]
public sealed class RaEmailProceso
{
    [Key]
    [Column("id_email_proceso")]
    public int IdEmailProceso { get; set; }

    [Required]
    [MaxLength(80)]
    [Column("codigo_proceso")]
    public string CodigoProceso { get; set; } = string.Empty;

    [Required]
    [MaxLength(160)]
    [Column("nombre_proceso")]
    public string NombreProceso { get; set; } = string.Empty;

    [MaxLength(80)]
    [Column("entidad_negocio_default")]
    public string? EntidadNegocioDefault { get; set; }

    [Column("requiere_numero_radicado")]
    public bool RequiereNumeroRadicado { get; set; }

    [Column("activo")]
    public bool Activo { get; set; }
}
