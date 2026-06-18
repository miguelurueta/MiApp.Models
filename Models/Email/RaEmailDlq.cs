using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Email;

[Table("ra_email_dlq")]
public sealed class RaEmailDlq
{
    [Key]
    [Column("id_email_dlq")]
    public long IdEmailDlq { get; set; }

    [Column("id_email_outbox")]
    public long IdEmailOutbox { get; set; }

    [Required]
    [MaxLength(80)]
    [Column("message_id")]
    public string MessageId { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    [Column("correlation_id")]
    public string CorrelationId { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    [Column("codigo_proceso")]
    public string CodigoProceso { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    [Column("entidad_negocio")]
    public string EntidadNegocio { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    [Column("id_entidad_negocio")]
    public string IdEntidadNegocio { get; set; } = string.Empty;

    [MaxLength(80)]
    [Column("numero_radicado")]
    public string? NumeroRadicado { get; set; }

    [MaxLength(160)]
    [Column("referencia_funcional")]
    public string? ReferenciaFuncional { get; set; }

    [MaxLength(80)]
    [Column("proveedor_envio")]
    public string? ProveedorEnvio { get; set; }

    [MaxLength(80)]
    [Column("tipo_envio")]
    public string? TipoEnvio { get; set; }

    [Column("intento")]
    public int Intento { get; set; }

    [MaxLength(80)]
    [Column("error_code")]
    public string? ErrorCode { get; set; }

    [Column("error_message")]
    public string? ErrorMessage { get; set; }

    [Column("fallido_at_utc")]
    public DateTime? FallidoAtUtc { get; set; }

    [Column("reprocesado")]
    public bool Reprocesado { get; set; }

    [Column("reprocesado_at_utc")]
    public DateTime? ReprocesadoAtUtc { get; set; }

    [MaxLength(120)]
    [Column("reprocesado_by")]
    public string? ReprocesadoBy { get; set; }
}
