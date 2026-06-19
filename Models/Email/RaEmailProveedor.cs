using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Email;

[Table("ra_email_proveedor")]
public sealed class RaEmailProveedor
{
    [Key]
    [Column("id_email_proveedor")]
    public int IdEmailProveedor { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("codigo")]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    [Column("descripcion_proveedor")]
    public string DescripcionProveedor { get; set; } = string.Empty;

    [MaxLength(500)]
    [Column("detalle_proveedor")]
    public string? DetalleProveedor { get; set; }

    [Column("permite_certificado")]
    public int PermiteCertificado { get; set; }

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
