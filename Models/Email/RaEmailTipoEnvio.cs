using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Email;

[Table("ra_email_tipo_envio")]
public sealed class RaEmailTipoEnvio
{
    [Key]
    [Column("id_email_tipo_envio")]
    public int IdEmailTipoEnvio { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("codigo_tipo_envio")]
    public string CodigoTipoEnvio { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    [Column("nombre_tipo_envio")]
    public string NombreTipoEnvio { get; set; } = string.Empty;

    [Column("requiere_certificado")]
    public bool RequiereCertificado { get; set; }

    [Column("activo")]
    public bool Activo { get; set; }
}
