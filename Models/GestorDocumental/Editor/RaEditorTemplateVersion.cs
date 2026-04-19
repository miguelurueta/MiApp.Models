using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.GestorDocumental.Editor
{
    [Table("ra_editor_template_versions")]
    public sealed class RaEditorTemplateVersion
    {
        [Key]
        [Column("template_version_id")]
        public long TemplateVersionId { get; set; }

        [Column("template_definition_id")]
        public long TemplateDefinitionId { get; set; }

        [Column("version_number")]
        public int VersionNumber { get; set; }

        [Required]
        [Column("template_html")]
        public string TemplateHtml { get; set; } = null!;

        [Column("is_active")]
        public bool IsActive { get; set; }

        [Column("is_published")]
        public bool IsPublished { get; set; }

        [Column("created_by")]
        public string? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }
    }
}
