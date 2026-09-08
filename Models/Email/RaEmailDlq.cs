using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Email;

[Table("ra_email_dlq")]
public sealed class RaEmailDlq
{
    [Key]
    [Column("id_email_dlq")]
    public int IdEmailDlq { get; set; }

    [Column("id_email_outbox")]
    public int? IdEmailOutbox { get; set; }

    [Required]
    [MaxLength(80)]
    [Column("message_id")]
    public string MessageId { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    [Column("correlation_id")]
    public string CorrelationId { get; set; } = string.Empty;

    [MaxLength(80)]
    [Column("codigo_proceso")]
    public string? CodigoProceso { get; set; }

    [MaxLength(100)]
    [Column("entidad_negocio")]
    public string? EntidadNegocio { get; set; }

    [MaxLength(100)]
    [Column("id_entidad_negocio")]
    public string? IdEntidadNegocio { get; set; }

    [MaxLength(80)]
    [Column("numero_radicado")]
    public string? NumeroRadicado { get; set; }

    [MaxLength(150)]
    [Column("referencia_funcional")]
    public string? ReferenciaFuncional { get; set; }

    [MaxLength(50)]
    [Column("proveedor_envio")]
    public string? ProveedorEnvio { get; set; }

    [MaxLength(50)]
    [Column("tipo_envio")]
    public string? TipoEnvio { get; set; }

    [Required]
    [Column("payload")]
    public string Payload { get; set; } = string.Empty;

    [Column("intento")]
    public int Intento { get; set; }

    [MaxLength(120)]
    [Column("error_code")]
    public string? ErrorCode { get; set; }

    [Column("error_message")]
    public string? ErrorMessage { get; set; }

    [Column("fallido_at")]
    public DateTime FallidoAt { get; set; }

    [Column("reprocesado")]
    public int Reprocesado { get; set; }

    [Column("reprocesado_at")]
    public DateTime? ReprocesadoAt { get; set; }

    [MaxLength(50)]
    [Column("reprocesado_by")]
    public string? ReprocesadoBy { get; set; }

    [Column("estado")]
    public int Estado { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [MaxLength(50)]
    [Column("created_by")]
    public string? CreatedBy { get; set; }
}
