using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.GestorDocumental.Editor
{
    [Table("ra_editor_document_images")]
    public class RaEditorDocumentImage
    {
        [Key]
        [Column("ImageId")]
        public long ImageId { get; set; }

        [Required]
        [Column("ImageUid")]
        public string ImageUid { get; set; } = null!;

        [Required]
        [Column("FileName")]
        public string FileName { get; set; } = null!;

        [Required]
        [Column("ContentType")]
        public string ContentType { get; set; } = null!;

        [Column("FileSize")]
        public long FileSize { get; set; }

        [Required]
        [Column("StorageTypeCode")]
        public string StorageTypeCode { get; set; } = null!;

        [Column("ImageBytes")]
        public byte[]? ImageBytes { get; set; }

        [Column("StoragePath")]
        public string? StoragePath { get; set; }

        [Column("PublicUrl")]
        public string? PublicUrl { get; set; }

        [Column("CreatedBy")]
        public string? CreatedBy { get; set; }

        [Column("CreatedAt")]
        public DateTime? CreatedAt { get; set; }

        [Column("DeletedAt")]
        public DateTime? DeletedAt { get; set; }
    }
}
