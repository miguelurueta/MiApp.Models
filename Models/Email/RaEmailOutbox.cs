using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Email;

[Table("ra_email_outbox")]
public sealed class RaEmailOutbox
{
    [Key]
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
    [Column("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    [Required]
    [MaxLength(80)]
    [Column("proveedor_envio")]
    public string ProveedorEnvio { get; set; } = string.Empty;

    [Required]
    [MaxLength(80)]
    [Column("tipo_envio")]
    public string TipoEnvio { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    [Column("from_email")]
    public string FromEmail { get; set; } = string.Empty;

    [MaxLength(160)]
    [Column("from_name")]
    public string? FromName { get; set; }

    [Required]
    [Column("to_json")]
    public string ToJson { get; set; } = string.Empty;

    [Column("cc_json")]
    public string? CcJson { get; set; }

    [Column("bcc_json")]
    public string? BccJson { get; set; }

    [Required]
    [MaxLength(240)]
    [Column("subject")]
    public string Subject { get; set; } = string.Empty;

    [Column("html_body")]
    public string? HtmlBody { get; set; }

    [Column("text_body")]
    public string? TextBody { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("estado_envio")]
    public string EstadoEnvio { get; set; } = string.Empty;

    [Column("requiere_certificado")]
    public bool RequiereCertificado { get; set; }

    [Column("intento")]
    public int Intento { get; set; }

    [Column("created_at_utc")]
    public DateTime? CreatedAtUtc { get; set; }

    [Column("updated_at_utc")]
    public DateTime? UpdatedAtUtc { get; set; }

    [Column("sent_at_utc")]
    public DateTime? SentAtUtc { get; set; }

    [Column("failed_at_utc")]
    public DateTime? FailedAtUtc { get; set; }

    [Column("next_attempt_at_utc")]
    public DateTime? NextAttemptAtUtc { get; set; }
}
