using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Email;

[Table("ra_email_evidencia_certificada")]
public sealed class RaEmailEvidenciaCertificada
{
    [Key]
    [Column("id_email_evidencia_certificada")]
    public int IdEmailEvidenciaCertificada { get; set; }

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

    [MaxLength(150)]
    [Column("certimail_message_id")]
    public string? CertimailMessageId { get; set; }

    [Required]
    [MaxLength(255)]
    [Column("destinatario_original")]
    public string DestinatarioOriginal { get; set; } = string.Empty;

    [Required]
    [MaxLength(300)]
    [Column("destinatario_certificado")]
    public string DestinatarioCertificado { get; set; } = string.Empty;

    [MaxLength(500)]
    [Column("ruta_acuse_pdf")]
    public string? RutaAcusePdf { get; set; }

    [MaxLength(500)]
    [Column("ruta_cadena_custodia_xml")]
    public string? RutaCadenaCustodiaXml { get; set; }

    [MaxLength(128)]
    [Column("hash_acuse_pdf")]
    public string? HashAcusePdf { get; set; }

    [MaxLength(128)]
    [Column("hash_cadena_custodia_xml")]
    public string? HashCadenaCustodiaXml { get; set; }

    [Column("fecha_envio")]
    public DateTime? FechaEnvio { get; set; }

    [Column("fecha_entrega")]
    public DateTime? FechaEntrega { get; set; }

    [Column("fecha_apertura")]
    public DateTime? FechaApertura { get; set; }

    [Column("fecha_estampado_legal")]
    public DateTime? FechaEstampadoLegal { get; set; }

    [MaxLength(120)]
    [Column("estado_traza_smtp")]
    public string? EstadoTrazaSmtp { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("estado_evidencia")]
    public string EstadoEvidencia { get; set; } = "PENDIENTE";

    [MaxLength(500)]
    [Column("observacion")]
    public string? Observacion { get; set; }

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
