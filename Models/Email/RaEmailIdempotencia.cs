using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Email;

[Table("ra_email_idempotencia")]
public sealed class RaEmailIdempotencia
{
    [Key]
    [Column("id_email_idempotencia")]
    public long IdEmailIdempotencia { get; set; }

    [Required]
    [MaxLength(120)]
    [Column("idempotency_key")]
    public string IdempotencyKey { get; set; } = string.Empty;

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

    [Column("created_at_utc")]
    public DateTime? CreatedAtUtc { get; set; }
}
