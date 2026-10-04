using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Email;

[Table("ra_email_configuracion_empresa")]
public sealed class RaEmailConfiguracionEmpresa
{
    [Key]
    [Column("id_email_configuracion_empresa")]
    public int IdEmailConfiguracionEmpresa { get; set; }

    [Column("id_empresa")]
    public int IdEmpresa { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("from_email")]
    public string FromEmail { get; set; } = string.Empty;

    [MaxLength(255)]
    [Column("from_name")]
    public string? FromName { get; set; }

    [Column("estado")]
    public int Estado { get; set; }
}
