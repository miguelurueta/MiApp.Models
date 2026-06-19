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
    [Column("codigo")]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    [Column("descripcion_proceso")]
    public string DescripcionProceso { get; set; } = string.Empty;

    [MaxLength(500)]
    [Column("detalle_proceso")]
    public string? DetalleProceso { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("proveedor_envio_defecto")]
    public string ProveedorEnvioDefecto { get; set; } = "AZURE_ACS";

    [Required]
    [MaxLength(50)]
    [Column("tipo_envio_defecto")]
    public string TipoEnvioDefecto { get; set; } = "NORMAL";

    [Column("requiere_certificado")]
    public int RequiereCertificado { get; set; }

    [Column("requiere_radicado")]
    public int RequiereRadicado { get; set; }

    [MaxLength(50)]
    [Column("referencia_principal")]
    public string? ReferenciaPrincipal { get; set; }

    [MaxLength(100)]
    [Column("entidad_negocio_sugerida")]
    public string? EntidadNegocioSugerida { get; set; }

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
