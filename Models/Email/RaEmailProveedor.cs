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
    [Column("codigo_proveedor")]
    public string CodigoProveedor { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    [Column("nombre_proveedor")]
    public string NombreProveedor { get; set; } = string.Empty;

    [Column("activo")]
    public bool Activo { get; set; }

    [Column("created_at_utc")]
    public DateTime? CreatedAtUtc { get; set; }

    [Column("updated_at_utc")]
    public DateTime? UpdatedAtUtc { get; set; }
}
