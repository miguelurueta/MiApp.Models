using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Email;

[Table("ra_email_outbox")]
public sealed class RaEmailOutbox
{
    [Column("cantidad_adjuntos")] public int CantidadAdjuntos { get; set; }
    [MaxLength(64), Column("hash_manifiesto_adjuntos")] public string? HashManifiestoAdjuntos { get; set; }
    [Key]
    [Column("id_email_outbox")]
    public int IdEmailOutbox { get; set; }

    [Column("id_email_proceso")]
    public int? IdEmailProceso { get; set; }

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

    [Required]
    [MaxLength(80)]
    [Column("message_id")]
    public string MessageId { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    [Column("correlation_id")]
    public string CorrelationId { get; set; } = string.Empty;

    [MaxLength(180)]
    [Column("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("proveedor_envio")]
    public string ProveedorEnvio { get; set; } = "AZURE_ACS";

    [Required]
    [MaxLength(50)]
    [Column("tipo_envio")]
    public string TipoEnvio { get; set; } = "NORMAL";

    [Column("requiere_certificado")]
    public int RequiereCertificado { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("from_email")]
    public string FromEmail { get; set; } = string.Empty;

    [MaxLength(255)]
    [Column("from_name")]
    public string? FromName { get; set; }

    [Required]
    [Column("to_emails")]
    public string ToEmails { get; set; } = string.Empty;

    [Column("cc_emails")]
    public string? CcEmails { get; set; }

    [Column("bcc_emails")]
    public string? BccEmails { get; set; }

    [Required]
    [MaxLength(500)]
    [Column("subject")]
    public string Subject { get; set; } = string.Empty;

    [Column("html_body")]
    public string? HtmlBody { get; set; }

    [Column("text_body")]
    public string? TextBody { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("estado_envio")]
    public string EstadoEnvio { get; set; } = "EN_COLA";

    [Column("intento")]
    public int Intento { get; set; }

    [MaxLength(150)]
    [Column("provider_message_id")]
    public string? ProviderMessageId { get; set; }

    [Column("queued_at")]
    public DateTime? QueuedAt { get; set; }

    [Column("last_attempt_at")]
    public DateTime? LastAttemptAt { get; set; }

    [Column("sent_at")]
    public DateTime? SentAt { get; set; }

    [Column("delivered_at")]
    public DateTime? DeliveredAt { get; set; }

    [Column("failed_at")]
    public DateTime? FailedAt { get; set; }

    [MaxLength(120)]
    [Column("error_code")]
    public string? ErrorCode { get; set; }

    [Column("error_message")]
    public string? ErrorMessage { get; set; }

    [Column("id_email_outbox_origen")]
    public int? IdEmailOutboxOrigen { get; set; }

    [MaxLength(80)]
    [Column("message_id_origen")]
    public string? MessageIdOrigen { get; set; }

    [Required]
    [MaxLength(30)]
    [Column("tipo_operacion")]
    public string TipoOperacion { get; set; } = "ENVIO";

    [Column("estado")]
    public int Estado { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [MaxLength(50)]
    [Column("created_by")]
    public string? CreatedBy { get; set; }
}
