using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Email;

[Table("ra_email_evidencia_certificada")]
public sealed class RaEmailEvidenciaCertificada
{
    [Key]
    [Column("id_email_evidencia_certificada")]
    public long IdEmailEvidenciaCertificada { get; set; }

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

    [MaxLength(80)]
    [Column("codigo_proceso")]
    public string CodigoProceso { get; set; } = string.Empty;

    [MaxLength(80)]
    [Column("entidad_negocio")]
    public string EntidadNegocio { get; set; } = string.Empty;

    [MaxLength(80)]
    [Column("id_entidad_negocio")]
    public string IdEntidadNegocio { get; set; } = string.Empty;

    [MaxLength(80)]
    [Column("numero_radicado")]
    public string? NumeroRadicado { get; set; }

    [MaxLength(160)]
    [Column("referencia_funcional")]
    public string? ReferenciaFuncional { get; set; }

    [MaxLength(120)]
    [Column("certimail_message_id")]
    public string? CertimailMessageId { get; set; }

    [Column("ruta_acuse_pdf")]
    public string? RutaAcusePdf { get; set; }

    [Column("ruta_cadena_custodia_xml")]
    public string? RutaCadenaCustodiaXml { get; set; }

    [MaxLength(128)]
    [Column("hash_acuse_pdf")]
    public string? HashAcusePdf { get; set; }

    [MaxLength(128)]
    [Column("hash_cadena_custodia_xml")]
    public string? HashCadenaCustodiaXml { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("estado_evidencia")]
    public string EstadoEvidencia { get; set; } = string.Empty;

    [Column("fecha_envio_utc")]
    public DateTime? FechaEnvioUtc { get; set; }

    [Column("fecha_entrega_utc")]
    public DateTime? FechaEntregaUtc { get; set; }

    [Column("fecha_apertura_utc")]
    public DateTime? FechaAperturaUtc { get; set; }

    [Column("fecha_estampado_legal_utc")]
    public DateTime? FechaEstampadoLegalUtc { get; set; }
}
