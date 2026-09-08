using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Email;

[Table("ra_email_webhook_evento")]
public sealed class RaEmailWebhookEvento
{
    [Key]
    [Column("id_email_webhook_evento")]
    public int IdEmailWebhookEvento { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("proveedor_envio")]
    public string ProveedorEnvio { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    [Column("event_id")]
    public string EventId { get; set; } = string.Empty;

    [MaxLength(150)]
    [Column("event_type")]
    public string? EventType { get; set; }

    [MaxLength(80)]
    [Column("message_id")]
    public string? MessageId { get; set; }

    [MaxLength(120)]
    [Column("correlation_id")]
    public string? CorrelationId { get; set; }

    [MaxLength(150)]
    [Column("provider_message_id")]
    public string? ProviderMessageId { get; set; }

    [MaxLength(150)]
    [Column("certimail_message_id")]
    public string? CertimailMessageId { get; set; }

    [MaxLength(100)]
    [Column("estado_externo")]
    public string? EstadoExterno { get; set; }

    [MaxLength(50)]
    [Column("estado_interno")]
    public string? EstadoInterno { get; set; }

    [Column("payload")]
    public string? Payload { get; set; }

    [Column("procesado")]
    public int Procesado { get; set; }

    [Column("procesado_at")]
    public DateTime? ProcesadoAt { get; set; }

    [MaxLength(120)]
    [Column("error_code")]
    public string? ErrorCode { get; set; }

    [Column("error_message")]
    public string? ErrorMessage { get; set; }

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
