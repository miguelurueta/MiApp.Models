using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.GestorDocumental.Editor
{
    [Table("ra_editor_documents")]
    public class RaEditorDocument
    {
        [Key]
        [Column("DocumentId")]
        public long DocumentId { get; set; }

        [Column("TemplateId")]
        public long? TemplateId { get; set; }

        [Column("TemplateVersion")]
        public int? TemplateVersion { get; set; }

        [Column("DocumentTitle")]
        public string? DocumentTitle { get; set; }

        [Required]
        [Column("FormatCode")]
        public string FormatCode { get; set; } = null!;

        [Required]
        [Column("DocumentHtml")]
        public string DocumentHtml { get; set; } = null!;

        [Required]
        [Column("StatusCode")]
        public string StatusCode { get; set; } = null!;

        [Column("CreatedBy")]
        public string? CreatedBy { get; set; }

        [Column("UpdatedBy")]
        public string? UpdatedBy { get; set; }

        [Column("CreatedAt")]
        public DateTime? CreatedAt { get; set; }

        [Column("UpdatedAt")]
        public DateTime? UpdatedAt { get; set; }
    }
}
