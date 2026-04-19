using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiApp.Models.Models.GestorDocumental.Editor
{
    [Table("ra_editor_template_definitions")]
    public sealed class RaEditorTemplateDefinition
    {
        [Key]
        [Column("template_definition_id")]
        public long TemplateDefinitionId { get; set; }

        [Required]
        [Column("template_code")]
        public string TemplateCode { get; set; } = null!;

        [Required]
        [Column("template_name")]
        public string TemplateName { get; set; } = null!;

        [Column("module_name")]
        public string? ModuleName { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; }

        [Column("created_by")]
        public string? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime? CreatedAt { get; set; }
    }
}
