using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.GestorDocumental.Editor
{
    [Table("ra_editor_document_images")]
    public class RaEditorDocumentImage
    {
        [Key]
        [Column("image_id")]
        public long ImageId { get; set; }

        [Required]
        [Column("image_uid")]
        public string ImageUid { get; set; } = null!;

        [Required]
        [Column("file_name")]
        public string FileName { get; set; } = null!;

        [Required]
        [Column("content_type")]
        public string ContentType { get; set; } = null!;

        [Column("file_size")]
        public long FileSize { get; set; }

        [Required]
        [Column("storage_type_code")]
        public string StorageTypeCode { get; set; } = null!;

        [Column("image_bytes")]
        public byte[]? ImageBytes { get; set; }

        [Column("storage_path")]
        public string? StoragePath { get; set; }

        [Column("public_url")]
        public string? PublicUrl { get; set; }

        [Column("created_by")]
        public string? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }

        [Column("deleted_at")]
        public DateTime? DeletedAt { get; set; }
    }
}
