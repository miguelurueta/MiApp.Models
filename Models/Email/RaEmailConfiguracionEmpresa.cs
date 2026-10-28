using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Email;

[Table("ra_email_configuracion_empresa")]
public sealed class RaEmailConfiguracionEmpresa
{
    [Key, Column("id_email_configuracion_empresa")]
    public int IdEmailConfiguracionEmpresa { get; set; }
    [Column("id_empresa")]
    public int IdEmpresa { get; set; }
    [Required, MaxLength(255), Column("from_email")]
    public string FromEmail { get; set; } = string.Empty;
    [MaxLength(150), Column("nombre_remitente")]
    public string? NombreRemitente { get; set; }
    [Column("estado")]
    public int Estado { get; set; }
    [Column("fecha_creacion")]
    public DateTime FechaCreacion { get; set; }
    [Column("fecha_actualizacion")]
    public DateTime? FechaActualizacion { get; set; }
    [MaxLength(50), Column("creado_por")]
    public string? CreadoPor { get; set; }
}
