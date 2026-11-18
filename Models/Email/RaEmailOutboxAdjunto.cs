using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.Email;

[Table("ra_email_outbox_adjunto")]
public sealed class RaEmailOutboxAdjunto
{
    [Key, Column("id_email_outbox_adjunto")] public long IdEmailOutboxAdjunto { get; set; }
    [Column("id_email_outbox")] public int IdEmailOutbox { get; set; }
    [Required, MaxLength(1024), Column("referencia_archivo")] public string ReferenciaArchivo { get; set; } = "";
    [Required, MaxLength(255), Column("nombre_archivo")] public string NombreArchivo { get; set; } = "";
    [Required, MaxLength(255), Column("tipo_contenido")] public string TipoContenido { get; set; } = "";
    [Column("tamano_bytes")] public long TamanoBytes { get; set; }
    [Required, StringLength(64), Column("hash_sha256")] public string HashSha256 { get; set; } = "";
    [Column("orden")] public int Orden { get; set; }
    [Required, MaxLength(20), Column("rol_adjunto")] public string RolAdjunto { get; set; } = "ANEXO";
    [MaxLength(10), Column("nombre_gabinete_origen")] public string? NombreGabineteOrigen { get; set; }
    [Column("id_documento_origen")] public long? IdDocumentoOrigen { get; set; }
    [MaxLength(100), Column("version_origen")] public string? VersionOrigen { get; set; }
    [Column("created_at")] public DateTime CreatedAt { get; set; }
    [Required, MaxLength(50), Column("created_by")] public string CreatedBy { get; set; } = "";
}
